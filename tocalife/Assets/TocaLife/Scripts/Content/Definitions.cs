using System;
using UnityEngine;

namespace TocaLife.Content
{
    /// <summary>アイテムのカテゴリ。相互作用ルールの解決に使う。</summary>
    public enum ItemCategory
    {
        Generic,   // ただ持てるだけ
        Food,      // 食べさせると消費される
        Drink,     // 飲ませると消費される
        Toy,       // 遊ぶ反応
        Wearable   // 着せる（拡張用）
    }

    /// <summary>
    /// アイテム定義。ScriptableObject でも生成できるが、コード既定カタログでも使う。
    /// データ駆動化の中心：これを増やすだけでアイテムが増える。
    /// </summary>
    [Serializable]
    public class ItemDefinition
    {
        public string key;               // 一意キー（セーブ復元用）
        public string displayName;
        public ItemCategory category = ItemCategory.Generic;
        public Color color = Color.white;
        public ShapeType shape = ShapeType.RoundedRect;
        public int pixelSize = 96;
        public bool holdable = true;     // キャラの手に持てるか
    }

    public enum ShapeType { Circle, RoundedRect }

    /// <summary>キャラ定義。</summary>
    [Serializable]
    public class CharacterDefinition
    {
        public string key;
        public string displayName;
        public Color bodyColor = new Color(0.90f, 0.55f, 0.35f);
        public Color headColor = new Color(1.0f, 0.85f, 0.70f);
    }

    /// <summary>ロケーション定義（背景色・初期配置など）。</summary>
    [Serializable]
    public class LocationDefinition
    {
        public string key;
        public string displayName;
        public Color backgroundColor = new Color(0.86f, 0.93f, 0.98f);
        public Color floorColor = new Color(0.80f, 0.72f, 0.60f);
    }
}
