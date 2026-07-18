# TocaLife クローン（Unity / モバイル向け）

Toca Life World 的な**オープンエンドのごっこ遊びサンドボックス**を、
独自アセット前提で自作するための **Unity プロジェクト・ソース一式**。

> 権利注意: Toca Boca / Toca Life World は Toca Boca AB の商標・著作物。
> 本コードは「同種の遊び」を独自の世界観・名称・アセットで作るための土台であり、
> 本家のアセット・ロゴ・名称は使用していません（プレースホルダはコード生成）。

## 特徴

- **素材ゼロで即Play可能**: スプライトは `ProceduralSprite` がコード生成するので、
  画像を1枚も用意しなくても動作確認できる（本番アートに差し替える前提）。
- **データ駆動**: アイテム/キャラ/ロケーションは定義データを増やすだけで拡張できる。
- **MVPの遊びループを実装済み**: ドラッグ移動・手に持つ・食べる/遊ぶ反応・セーブ/ロード。

## 動作要件

- Unity **2021.3 LTS 以降**（2022 LTS 推奨）。
- テンプレートは **2D**（Built-in か URP どちらでも可。まずは 2D で可）。

## セットアップ手順

1. Unity Hub で新規プロジェクトを **2D** テンプレートで作成。
2. 本リポジトリの **`Assets/TocaLife`** フォルダを、作成したプロジェクトの
   `Assets/` 配下にコピーする。
3. **重要**: `Edit > Project Settings > Player > Active Input Handling` を
   **`Both`**（または `Input Manager (Old)`）に設定する。
   （このプロジェクトは従来 Input API を使用。UI ボタンとドラッグ操作の両方に必要）
4. 空のシーン（デフォルトの SampleScene で可）を開いて **Play** を押すだけ。
   `GameBootstrap` が起動時にカメラ/入力/UI/ワールドを自動構築する。

## 操作方法

- **アイテム/キャラをドラッグ**して動かす。
- アイテムを**キャラの上でドロップ**すると相互作用：
  - 食べ物/飲み物 → キャラが「もぐもぐ」して消費される。
  - おもちゃ → キャラが反応して手に持つ。
  - その他持てる物 → 手に持つ。
- 下部の**パレット**をタップ → アイテムを新しく出す。
- 右上 **セーブ** → 現在の配置を保存。**リセット** → 初期状態に戻す。
- 配置は定期オートセーブされ、次回起動時に復元される。

## アーキテクチャ

```
Scripts/
  Core/
    GameBootstrap.cs   … 起動エントリ（空シーンで自動構築）
    GameManager.cs     … 生成ファクトリ＋ワールド管理＋セーブ連携の中枢
    TouchInputManager.cs … タップ/ドラッグ入力（マウス&タッチ両対応）
  Entities/
    IDraggable.cs      … ドラッグ対象の共通IF
    DraggableItem.cs   … 掴む/運ぶ/離す/最前面化、手への着脱
    Character.cs       … 移動・手に保持・食べる/遊ぶ反応
    SortingLayers.cs   … 2Dの重なり順管理
  Interaction/
    InteractionSystem.cs … ドロップ時のルール解決（カテゴリ基準）
  Content/
    Definitions.cs     … Item/Character/Location 定義（データ駆動の中心）
    ContentCatalog.cs  … key→定義の索引
    DefaultCatalog.cs  … 既定コンテンツ（コード定義）
  Save/
    SceneStateData.cs  … 保存形式(JSON)
    SaveSystem.cs      … persistentDataPath への保存/読込
  Util/
    ProceduralSprite.cs … プレースホルダ図形生成
  UI/
    HudController.cs   … パレット/セーブ/リセット（uGUIをランタイム生成）
```

データフロー: `GameBootstrap` → `GameManager` がカタログから生成 →
`TouchInputManager` がドラッグ → 離すと `InteractionSystem` が反応を解決 →
`SaveSystem` が状態を永続化。

## 拡張のしかた

- **アイテム追加**: `Content/DefaultCatalog.cs` に `ItemDefinition` を1つ足すだけ。
  `category` を `Food/Drink/Toy/Generic` から選ぶと反応が変わる。
- **キャラ追加**: 同ファイルに `CharacterDefinition` を追加。
- **本番アート化**: `ProceduralSprite` 生成を、実スプライトの読み込みに差し替える
  （`ItemDefinition` に `Sprite` 参照や Addressables キーを持たせる）。
- **相互作用の高度化**: `InteractionSystem` のカテゴリ分岐を、
  ScriptableObject の `InteractionRule` テーブルに置き換える。

## 次のロードマップ

- 複数ロケーション＋アイテムの持ち運び（バッグ/インベントリ）
- 着替えシステム（アバターのパーツ分割・差し替え）
- ScriptableObject 化とエディタ拡張によるコンテンツ量産
- 実機テストと描画最適化（Sprite Atlas / Draw Call / URP 2D）

詳細は親フォルダの `toca_life_implementation_plan.md` を参照。
