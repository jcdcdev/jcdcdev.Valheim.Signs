#!/usr/bin/env python3
"""Sync markdown pages from docs/wiki to the Thunderstore package wiki."""

from __future__ import annotations

import argparse
import json
import os
import re
import sys
import unicodedata
from pathlib import Path
from urllib import error, parse, request

DEFAULT_API = "https://thunderstore.io"
DEFAULT_NAMESPACE = "jcdcdev"
DEFAULT_PACKAGE = "Signs"
DEFAULT_COMMUNITY = "valheim"
DEFAULT_REPO = "jcdcdev/jcdcdev.Valheim.Signs"
DEFAULT_BRANCH = "main"

REPO_ROOT = Path(__file__).resolve().parent.parent
LINK_PATTERN = re.compile(r"(!?\[[^\]]*\]\()([^)\s]+)(\))")
EXTERNAL_PREFIXES = ("http://", "https://", "mailto:", "#", "/")


class ApiError(RuntimeError):
    pass


class LocalPage:
    def __init__(self, path: Path, repo_root: Path, title: str, body: str):
        self.path = path
        self.repo_root = repo_root
        self.repo_path = path.relative_to(repo_root).as_posix()
        self.title = title
        self.body = body
        self.slug = slugify(title)


def slugify(value: str) -> str:
    value = unicodedata.normalize("NFKD", value).encode("ascii", "ignore").decode("ascii")
    value = re.sub(r"[^\w\s-]", "", value.lower())
    return re.sub(r"[-\s]+", "-", value).strip("-_")


def load_markdown_page(path: Path, repo_root: Path, title_override: str | None = None) -> LocalPage:
    text = path.read_text(encoding="utf-8").replace("\r\n", "\n")
    match = re.search(r"^#[ \t]+(.+?)[ \t]*$", text, flags=re.MULTILINE)
    if not match or text[: match.start()].strip():
        raise SystemExit(f"{path} must start with an H1 page title")
    title = title_override or match.group(1).strip()
    body = text[match.end() :].lstrip("\n")
    return LocalPage(path, repo_root, title, body)


def load_local_pages(wiki_dir: Path, repo_root: Path) -> list[LocalPage]:
    pages = [load_markdown_page(repo_root / "README.md", repo_root, title_override="About")]
    for path in sorted(wiki_dir.glob("*.md")):
        pages.append(load_markdown_page(path, repo_root))
    return sorted(pages, key=lambda page: page.slug)


def api_request(method: str, url: str, token: str | None, body: dict | None = None, allow_404: bool = False):
    headers = {
        "Accept": "application/json",
        "User-Agent": "jcdcdev-valheim-signs-wiki-sync",
    }
    data = None
    if body is not None:
        data = json.dumps(body).encode("utf-8")
        headers["Content-Type"] = "application/json"
    if token:
        headers["Authorization"] = f"Bearer {token}"
    req = request.Request(url, data=data, headers=headers, method=method)
    try:
        with request.urlopen(req, timeout=30) as response:
            payload = response.read().decode("utf-8")
    except error.HTTPError as exc:
        detail = exc.read().decode("utf-8", errors="replace")
        if allow_404 and exc.code == 404:
            return None
        raise ApiError(f"{method} {url} failed with HTTP {exc.code}: {detail[:500]}") from exc
    except error.URLError as exc:
        raise ApiError(f"{method} {url} failed: {exc.reason}") from exc
    return json.loads(payload) if payload else None


class WikiClient:
    def __init__(self, api: str, namespace: str, package: str, community: str):
        self.api = api.rstrip("/")
        self.namespace = namespace
        self.package = package
        self.community = community
        self.wiki_api_url = f"{self.api}/api/experimental/package/{parse.quote(namespace)}/{parse.quote(package)}/wiki/"

    def page_api_url(self, page_id: str) -> str:
        return f"{self.api}/api/experimental/wiki/page/{parse.quote(str(page_id))}/"

    def page_web_url(self, slug: str) -> str:
        return f"{self.api}/c/{parse.quote(self.community)}/p/{parse.quote(self.namespace)}/{parse.quote(self.package)}/wiki/{parse.quote(slug)}/"

    def fetch_pages(self, token: str | None) -> dict[str, dict]:
        wiki = api_request("GET", self.wiki_api_url, token, allow_404=True)
        if not wiki:
            return {}
        pages = {}
        for summary in wiki.get("pages") or []:
            page = api_request("GET", self.page_api_url(summary["id"]), token, allow_404=True)
            if page is not None:
                pages[page["title"].strip().lower()] = page
        return pages


def render_markdown(
    page: LocalPage,
    pages: list[LocalPage],
    page_urls: dict[str, str],
    repo: str,
    branch: str,
) -> str:
    pages_by_repo_path = {item.repo_path: item for item in pages}

    def replace_link(match: re.Match[str]) -> str:
        prefix, target, suffix = match.groups()
        if not target or target.startswith(EXTERNAL_PREFIXES):
            return match.group(0)
        path_part, separator, anchor = target.partition("#")
        if not path_part:
            return match.group(0)
        resolved = (page.path.parent / parse.unquote(path_part)).resolve()
        try:
            repo_path = resolved.relative_to(page.repo_root).as_posix()
        except ValueError as exc:
            raise SystemExit(f"{page.path} links outside the repository: {target}") from exc
        anchor_suffix = f"#{anchor}" if separator else ""
        if repo_path in pages_by_repo_path:
            wiki_page = pages_by_repo_path[repo_path]
            url = page_urls.get(repo_path, f"https://pending.invalid/{wiki_page.slug}")
            return f"{prefix}{url}{anchor_suffix}{suffix}"
        if repo_path.endswith(".md"):
            url = f"https://github.com/{repo}/blob/{branch}/{parse.quote(repo_path)}"
        else:
            url = f"https://raw.githubusercontent.com/{repo}/{branch}/{parse.quote(repo_path)}"
        return f"{prefix}{url}{anchor_suffix}{suffix}"

    return LINK_PATTERN.sub(replace_link, page.body)


def sync(args: argparse.Namespace) -> int:
    repo_root = args.repo_root
    wiki_dir = (repo_root / args.wiki_dir).resolve()
    local_pages = load_local_pages(wiki_dir, repo_root)
    client = WikiClient(args.api, args.namespace, args.package, args.community)
    token = os.environ.get("THUNDERSTORE_TOKEN", "").strip() or None

    if not args.dry_run and not token:
        raise SystemExit("THUNDERSTORE_TOKEN is required to update the Thunderstore wiki")

    remote_pages = client.fetch_pages(token)
    page_urls = {
        page.repo_path: client.page_web_url(remote_pages[page.title.lower()]["slug"])
        for page in local_pages
        if page.title.lower() in remote_pages
    }

    created: list[str] = []
    updated: list[str] = []
    unchanged: list[str] = []

    for page in local_pages:
        if page.title.lower() in remote_pages:
            continue
        content = render_markdown(page, local_pages, page_urls, args.repo, args.branch)
        if args.dry_run:
            created.append(page.title)
            page_urls[page.repo_path] = client.page_web_url(page.slug)
            continue
        result = api_request(
            "POST",
            client.wiki_api_url,
            token,
            {"title": page.title, "markdown_content": content},
        )
        remote_pages[page.title.lower()] = result
        page_urls[page.repo_path] = client.page_web_url(result["slug"])
        created.append(page.title)

    created_titles = set(created)
    for page in local_pages:
        remote = remote_pages.get(page.title.lower())
        content = render_markdown(page, local_pages, page_urls, args.repo, args.branch)
        if args.dry_run:
            if remote is None:
                continue
            if remote.get("title") != page.title or remote.get("markdown_content") != content:
                updated.append(page.title)
            else:
                unchanged.append(page.title)
            continue
        if remote is not None and remote.get("title") == page.title and remote.get("markdown_content") == content:
            if page.title not in created_titles:
                unchanged.append(page.title)
            continue
        result = api_request(
            "POST",
            client.wiki_api_url,
            token,
            {"id": remote["id"], "title": page.title, "markdown_content": content},
        )
        remote_pages[page.title.lower()] = result
        page_urls[page.repo_path] = client.page_web_url(result["slug"])
        if page.title not in created_titles:
            updated.append(page.title)

    prefix = "[dry run] " if args.dry_run else ""
    if created:
        verb = "Would create" if args.dry_run else "Created"
        print(prefix + verb + ":")
        for title in created:
            print(f"  - {title}")
    if updated:
        verb = "Would update" if args.dry_run else "Updated"
        print(prefix + verb + ":")
        for title in updated:
            print(f"  - {title}")
    if unchanged:
        print("Unchanged:")
        for title in unchanged:
            print(f"  - {title}")
    if not created and not updated:
        print(prefix + "Thunderstore wiki is up to date.")
    return 0


def parse_args(argv: list[str]) -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--dry-run", action="store_true", help="Show planned changes without writing")
    parser.add_argument("--namespace", default=DEFAULT_NAMESPACE)
    parser.add_argument("--package", default=DEFAULT_PACKAGE)
    parser.add_argument("--community", default=DEFAULT_COMMUNITY)
    parser.add_argument("--repo", default=DEFAULT_REPO)
    parser.add_argument("--branch", default=DEFAULT_BRANCH)
    parser.add_argument("--api", default=DEFAULT_API)
    parser.add_argument("--wiki-dir", default="docs/wiki")
    args = parser.parse_args(argv)
    args.repo_root = REPO_ROOT
    args.wiki_dir = str((REPO_ROOT / args.wiki_dir).resolve())
    return args


def main(argv: list[str] | None = None) -> int:
    args = parse_args(sys.argv[1:] if argv is None else argv)
    try:
        return sync(args)
    except ApiError as exc:
        print(f"error: {exc}", file=sys.stderr)
        return 1


if __name__ == "__main__":
    raise SystemExit(main())
