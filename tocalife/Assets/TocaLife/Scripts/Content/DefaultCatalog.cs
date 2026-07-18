using UnityEngine;

namespace TocaLife.Content
{
    /// <summary>
    /// 素材を用意しなくても即遊べるように、既定のコンテンツをコードで定義する。
    /// 本番では ScriptableObject / 外部データに置き換える想定。
    /// </summary>
    public static class DefaultCatalog
    {
        public static ContentCatalog Build()
        {
            var c = new ContentCatalog();

            c.AddLocation(new LocationDefinition
            {
                key = "living_room",
                displayName = "リビング",
                backgroundColor = new Color(0.87f, 0.94f, 0.99f),
                floorColor = new Color(0.82f, 0.71f, 0.56f)
            });

            c.AddCharacter(new CharacterDefinition
            {
                key = "char_mint", displayName = "ミント",
                bodyColor = new Color(0.30f, 0.75f, 0.65f),
                headColor = new Color(1.0f, 0.86f, 0.72f)
            });
            c.AddCharacter(new CharacterDefinition
            {
                key = "char_coral", displayName = "コーラル",
                bodyColor = new Color(0.95f, 0.50f, 0.45f),
                headColor = new Color(1.0f, 0.83f, 0.68f)
            });

            c.AddItem(new ItemDefinition
            {
                key = "apple", displayName = "りんご", category = ItemCategory.Food,
                color = new Color(0.90f, 0.25f, 0.25f), shape = ShapeType.Circle, pixelSize = 80
            });
            c.AddItem(new ItemDefinition
            {
                key = "burger", displayName = "バーガー", category = ItemCategory.Food,
                color = new Color(0.80f, 0.55f, 0.25f), shape = ShapeType.RoundedRect, pixelSize = 96
            });
            c.AddItem(new ItemDefinition
            {
                key = "juice", displayName = "ジュース", category = ItemCategory.Drink,
                color = new Color(0.95f, 0.75f, 0.20f), shape = ShapeType.RoundedRect, pixelSize = 70
            });
            c.AddItem(new ItemDefinition
            {
                key = "ball", displayName = "ボール", category = ItemCategory.Toy,
                color = new Color(0.30f, 0.55f, 0.95f), shape = ShapeType.Circle, pixelSize = 90
            });
            c.AddItem(new ItemDefinition
            {
                key = "book", displayName = "本", category = ItemCategory.Generic,
                color = new Color(0.55f, 0.40f, 0.85f), shape = ShapeType.RoundedRect, pixelSize = 96
            });
            c.AddItem(new ItemDefinition
            {
                key = "cup", displayName = "カップ", category = ItemCategory.Drink,
                color = new Color(0.95f, 0.95f, 0.98f), shape = ShapeType.RoundedRect, pixelSize = 72
            });

            return c;
        }
    }
}
