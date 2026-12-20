#!/usr/bin/env python3
"""Convert _trainer-prep/mcq-question-bank.csv rows into Matterpoll /poll commands.

Safe by default (--dry-run): prints exact /poll slash commands without touching Mattermost.
With --execute, posts each selected poll into #polls via the Mattermost REST API
using credentials provided via MM_ADMIN_USER / MM_ADMIN_PASS environment variables
or interactive getpass() prompt (never hardcoded or echoed).
"""
from __future__ import annotations

import argparse
import csv
import getpass
import json
import os
import ssl
import sys
import urllib.error
import urllib.request
from pathlib import Path


DEFAULT_CSV = (
    Path(__file__).resolve().parents[2] / "_trainer-prep" / "mcq-question-bank.csv"
)
DEFAULT_CHAT_URL = "https://azurelinuxvm.centralindia.cloudapp.azure.com/chat"


def quote_poll_arg(text: str) -> str:
    cleaned = " ".join(text.replace('"', "'").split())
    return f'"{cleaned}"'


def build_poll_command(row: dict[str, str], anonymous: bool = True, show_module: bool = True) -> str:
    question = (row.get("Question") or "").strip()
    mod = (row.get("Module #") or "").strip()
    prefix = f"[{mod}] " if (show_module and mod) else ""
    parts = [quote_poll_arg(f"{prefix}{question}")]
    for opt in ("Option A", "Option B", "Option C", "Option D"):
        val = (row.get(opt) or "").strip()
        if val:
            label = opt.replace("Option ", "")
            parts.append(quote_poll_arg(f"{label}. {val}"))
    cmd = "/poll " + " ".join(parts)
    if anonymous:
        cmd += " --anonymous"
    return cmd


def load_rows(csv_path: Path, module: str | None, day: str | None, limit: int | None, index: int | None = None) -> list[dict[str, str]]:
    with csv_path.open("r", encoding="utf-8-sig", newline="") as fh:
        rows = list(csv.DictReader(fh))
    if module:
        rows = [r for r in rows if (r.get("Module #") or "").strip().lower() == module.strip().lower()]
    if day:
        rows = [r for r in rows if (r.get("Day #") or "").strip().lower() == day.strip().lower()]
    if index is not None:
        return [rows[index - 1]] if 1 <= index <= len(rows) else []
    if limit is not None and limit > 0:
        rows = rows[:limit]
    return rows


def export_markdown(rows: list[dict[str, str]], out_path: Path, anonymous: bool = True) -> None:
    lines = [
        "# Matterpoll Copy-Paste Poll Sheet (Trainer Only)",
        "",
        "Paste any `/poll` block directly into `#polls` when ready in class, or run:",
        "`python ATT-Classroom-Infrastructure/scripts/csv-to-matterpoll.py --module M01 --index 1 --execute`",
        "",
    ]
    current_group = None
    qnum = 0
    for r in rows:
        grp = (r.get("Day #", "").strip(), r.get("Module #", "").strip())
        if grp != current_group:
            current_group = grp
            qnum = 0
            lines.extend(["---", "", f"## {grp[0]} — {grp[1]}", ""])
        qnum += 1
        cmd = build_poll_command(r, anonymous=anonymous)
        ans = (r.get("Correct Option") or "").strip()
        just = " ".join((r.get("Justification") or "").split())
        lvl = (r.get("Complexity Level") or "").strip()
        lines.extend([
            f"### {grp[1]} Q{qnum} ({lvl})",
            "```text",
            cmd,
            "```",
            f"**Answer:** `{ans}` — {just}",
            "",
        ])
    out_path.write_text("\n".join(lines), encoding="utf-8")


def mm_request(base_url: str, path: str, method: str = "GET", token: str | None = None, payload: dict | None = None):
    headers = {"Content-Type": "application/json"}
    if token:
        headers["Authorization"] = f"Bearer {token}"
    data = json.dumps(payload).encode("utf-8") if payload is not None else None
    req = urllib.request.Request(f"{base_url.rstrip('/')}/api/v4{path}", data=data, headers=headers, method=method)
    ctx = ssl.create_default_context()
    with urllib.request.urlopen(req, context=ctx, timeout=15) as resp:
        raw = resp.read().decode("utf-8") or "{}"
        return resp.status, dict(resp.headers), json.loads(raw)


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description="Export or post Matterpoll /poll questions from MCQ CSV.")
    parser.add_argument("--csv", type=Path, default=DEFAULT_CSV, help="Path to MCQ CSV file")
    parser.add_argument("--module", help="Filter by Module # (e.g., M01)")
    parser.add_argument("--day", help="Filter by Day # (e.g., 'Day 1')")
    parser.add_argument("--index", type=int, help="Select 1-based question number inside filtered set")
    parser.add_argument("--limit", type=int, default=5, help="Max polls to emit/post (default: 5, 0 = all)")
    parser.add_argument("--no-anonymous", action="store_true", help="Omit --anonymous flag on /poll")
    parser.add_argument("--export-md", type=Path, help="Write grouped copy-paste /poll sheet to Markdown file")
    parser.add_argument("--chat-url", default=DEFAULT_CHAT_URL, help="Mattermost base URL ending in /chat")
    parser.add_argument("--team", default="att", help="Mattermost team name (default: att)")
    parser.add_argument("--channel", default="polls", help="Target channel name (default: polls)")
    parser.add_argument("--execute", action="store_true", help="Actually post selected polls into Mattermost")
    args = parser.parse_args(argv)

    if not args.csv.is_file():
        print(f"ERROR: CSV file not found: {args.csv}", file=sys.stderr)
        return 1

    rows = load_rows(args.csv, args.module, args.day, args.limit, args.index)
    if not rows:
        print("No matching rows found in CSV.")
        return 0

    if args.export_md:
        export_markdown(rows, args.export_md, anonymous=not args.no_anonymous)
        print(f"Exported {len(rows)} poll command(s) to {args.export_md}")
        if not args.execute:
            return 0

    commands = [build_poll_command(r, anonymous=not args.no_anonymous) for r in rows]
    if not args.execute:
        print(f"# Dry run ({len(commands)} poll command(s) from {args.csv.name}):")
        for idx, cmd in enumerate(commands, 1):
            print(f"{idx}. {cmd}")
        return 0

    user = os.environ.get("MM_ADMIN_USER") or input("Mattermost admin username: ").strip()
    pw = os.environ.get("MM_ADMIN_PASS") or getpass.getpass("Mattermost admin password: ")
    if not user or not pw:
        print("ERROR: Admin credentials required for --execute.", file=sys.stderr)
        return 1

    _, headers, _ = mm_request(args.chat_url, "/users/login", method="POST", payload={"login_id": user, "password": pw})
    token = headers.get("Token") or headers.get("token")
    _, _, team = mm_request(args.chat_url, f"/teams/name/{args.team}", token=token)
    _, _, channel = mm_request(args.chat_url, f"/teams/{team['id']}/channels/name/{args.channel}", token=token)

    for idx, cmd in enumerate(commands, 1):
        mm_request(
            args.chat_url,
            "/commands/execute",
            method="POST",
            token=token,
            payload={"channel_id": channel["id"], "command": cmd},
        )
        print(f"Posted poll {idx}/{len(commands)} to #{args.channel}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
