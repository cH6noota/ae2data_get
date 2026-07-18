# BACKLOG（作業キュー）

優先度順。各項目は **受け入れ条件(AC)** を満たし、`tools/verify.py` が RC=0 で
初めて完了 `[x]` にできる。1項目 = 1コミット。

---

## [ ] B1. 相互作用をデータ駆動化（InteractionRule テーブル）
- 現状: `InteractionSystem` がカテゴリ別 switch でハードコード。
- やること: `InteractionRule`（アイテムカテゴリ→効果種別）のリストを持ち、
  ルールテーブルで解決する形へ差し替える。既定ルールはコードで用意。
- AC:
  - `InteractionRule` 型が存在し、`InteractionSystem` がテーブルを参照して解決する。
  - 既存の挙動（Food/Drink=消費、Toy=遊ぶ+保持、Generic=保持）が維持される。
  - verify RC=0。

## [ ] B2. インベントリ（バッグ）と持ち運びの土台
- やること: プレイヤーが任意アイテムを「バッグ」に入れて保持できる仕組み。
  `Inventory` に key リストを保持し、パレット同様に取り出せる。
- AC:
  - `Inventory` 型が存在し、追加/取り出し API を持つ。
  - セーブ形式にバッグ内容が含まれ、round-trip で保持される。
  - verify RC=0。

## [ ] B3. 複数ロケーションと切替
- やること: ロケーションを複数定義し、UI から切替。切替時に現ワールドを退避し、
  対象ロケーションの状態を復元。バッグの中身はロケーションを跨いで保持。
- AC:
  - `LocationDefinition` が2つ以上。UI で切替できる。
  - ロケーションごとにシーン状態が独立して保存/復元される。
  - verify RC=0。

## [ ] B4. 着替えシステム（アバターのパーツ差し替え）
- やること: キャラを body/head/hair/outfit のパーツ合成に分割し、
  パーツ差し替えで見た目を変更（本家の「スキンメッシュ分割」の2D版）。
- AC:
  - `CharacterDefinition` がパーツ（色/形）を保持し、合成描画される。
  - パーツ変更 API があり、変更がセーブに反映される。
  - verify RC=0。

## [ ] B5. コンテンツの ScriptableObject 化＋エディタ生成メニュー
- やること: Item/Character/Location を ScriptableObject でも定義できるようにし、
  `Editor/` に生成メニューを追加。`DefaultCatalog` は移行フォールバックとして残す。
- AC:
  - ScriptableObject 版の定義クラスと、`ContentCatalog` への取り込み経路がある。
  - `Editor/` スクリプトは `#if UNITY_EDITOR` で保護。
  - verify RC=0。

## [ ] B6. サウンドフック
- やること: タップ/相互作用/保存にサウンドイベントを発火する `AudioHub`（素材は空でも可）。
- AC: `AudioHub` 経由でイベントが呼ばれる。verify RC=0。

## [ ] B7. セーブのスキーマ版管理とマイグレーション
- やること: `SceneStateData` に version を持たせ、旧版読込時に安全にマイグレート。
- AC: version フィールドがあり、旧形式でも例外を吐かず読める。verify RC=0。
