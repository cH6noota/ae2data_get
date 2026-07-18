#!/usr/bin/env python3
"""
TocaLife 自律ループ用の検証ゲート（Verify）。

Unity/.NET がヘッドレス環境で使えないため、コンパイラの代わりに
C# ソースの「構造的な健全性」を機械チェックする。完璧なコンパイル検証では
ないが、実際に起きがちな破壊（波括弧の不整合、存在しない自作 namespace の
using、型名の重複定義、namespace 欠落）を検出してループを止める役割を持つ。

終了コード: 0=OK / 1=検証失敗。
"""
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent          # tocalife/
SRC = ROOT / "Assets" / "TocaLife" / "Scripts"

errors = []
warnings = []


def strip_comments_strings(text: str) -> str:
    """波括弧カウント用に、コメント/文字列/文字リテラルを除去した近似テキストを返す。"""
    out = []
    i, n = 0, len(text)
    while i < n:
        c = text[i]
        two = text[i:i + 2]
        if two == "//":
            j = text.find("\n", i)
            i = n if j < 0 else j
            continue
        if two == "/*":
            j = text.find("*/", i + 2)
            i = n if j < 0 else j + 2
            continue
        if c == '"':
            # 逐語的文字列 @"..." も含めて素朴に閉じる
            i += 1
            while i < n:
                if text[i] == '\\':
                    i += 2
                    continue
                if text[i] == '"':
                    i += 1
                    break
                i += 1
            continue
        if c == "'":
            i += 1
            while i < n and text[i] != "'":
                i += 2 if text[i] == '\\' else 1
            i += 1
            continue
        out.append(c)
        i += 1
    return "".join(out)


def main() -> int:
    files = sorted(SRC.rglob("*.cs"))
    if not files:
        errors.append(f"No .cs files found under {SRC}")
        return report()

    declared_namespaces = set()
    declared_types = {}   # type name -> file
    used_toca_namespaces = []  # (ns, file)

    for f in files:
        text = f.read_text(encoding="utf-8")
        code = strip_comments_strings(text)
        rel = f.relative_to(ROOT)

        # 波括弧・丸括弧の balance
        if code.count("{") != code.count("}"):
            errors.append(f"{rel}: brace mismatch ({{={code.count('{')} }}={code.count('}')})")
        if code.count("(") != code.count(")"):
            errors.append(f"{rel}: paren mismatch (open={code.count('(')} close={code.count(')')})")

        # namespace 宣言
        ns_matches = re.findall(r"\bnamespace\s+([A-Za-z_][\w.]*)", code)
        if not ns_matches:
            warnings.append(f"{rel}: no namespace declared")
        for ns in ns_matches:
            declared_namespaces.add(ns)

        # 型宣言（class/struct/interface/enum）
        for m in re.finditer(r"\b(?:public|internal|abstract|sealed|static|partial|\s)*"
                             r"\b(class|struct|interface|enum)\s+([A-Za-z_]\w*)", code):
            name = m.group(2)
            if name in declared_types:
                errors.append(f"{rel}: duplicate type '{name}' "
                              f"(also in {declared_types[name]})")
            else:
                declared_types[name] = str(rel)

        # 自作 namespace の using を収集
        for m in re.finditer(r"\busing\s+(TocaLife[\w.]*)\s*;", code):
            used_toca_namespaces.append((m.group(1), str(rel)))

    # using TocaLife.* が実在する namespace か
    for ns, rel in used_toca_namespaces:
        if ns not in declared_namespaces:
            # 親 namespace（TocaLife 自体）も許容
            if ns == "TocaLife":
                continue
            errors.append(f"{rel}: using '{ns};' but no such namespace is declared")

    print(f"[verify] files={len(files)} "
          f"namespaces={len(declared_namespaces)} types={len(declared_types)}")
    return report()


def report() -> int:
    for w in warnings:
        print(f"  WARN  {w}")
    for e in errors:
        print(f"  FAIL  {e}")
    if errors:
        print(f"[verify] FAILED with {len(errors)} error(s)")
        return 1
    print("[verify] OK")
    return 0


if __name__ == "__main__":
    sys.exit(main())
