# 自律ループ開発プロトコル（Loop Engineering）

参考: クラスメソッド「ループエンジニアリング — Claude Code で自律ループを作る」

## 考え方

人間は **ゴールと停止条件を設計する** ことに専念し、
「観察 → 検証 → 次の指示」の反復（ループ制御）は仕組み側に移す。
各イテレーションは次の4フェーズを回す。

```
Plan  → BACKLOG から次の1項目を選び、受け入れ条件を確認
Act   → 実装（最小差分・1コミット単位）
Verify→ 機械検証ゲート `python3 tools/verify.py` を必ず実行
Observe→ 結果を PROGRESS.md に記録／失敗なら原因を特定して Act に戻る
```

## 1イテレーションの手順

1. **Plan**: `BACKLOG.md` 最上位の未完了項目を1つ選ぶ。受け入れ条件(AC)を読む。
2. **Act**: 実装する。スコープは小さく保ち、関係ないものは触らない。
3. **Verify**: `python3 tools/verify.py` を実行。**RC=0 でなければコミットしない**。
   - 検証はコンパイラの代替（構造チェック）。Unity 実機確認は人間の最終確認に委ねる。
4. **Observe & Record**: `PROGRESS.md` に「日付/項目/変更/検証結果」を追記。
5. **Commit**: 1項目 = 1コミット。`BACKLOG.md` の該当項目を `[x]` にする。
6. **Continue or Stop**: `GOAL.md` の停止条件を評価。満たせば停止、未達なら 1 に戻る。

## 検証ゲート（Verify）

- `tools/verify.py` … C# の構造健全性（波括弧整合・自作 namespace の using 実在・
  型の重複定義・namespace 欠落）を検査。破壊を検出したら **ループを止める**。
- 将来 .NET/Unity が使える環境では、ここに実コンパイル・EditMode テストを足す。

## 停止条件（人間が設計）

`GOAL.md` に記載。デフォルトは「BACKLOG を全消化」または「上限イテレーション到達」。

## 状態ファイル

| ファイル | 役割 |
|----------|------|
| `GOAL.md` | ゴールと停止条件（人間所有） |
| `BACKLOG.md` | 優先度付き作業キュー＋受け入れ条件 |
| `PROGRESS.md` | イテレーション記録（Plan-Act-Verify-Observe） |
| `tools/verify.py` | 機械検証ゲート |
