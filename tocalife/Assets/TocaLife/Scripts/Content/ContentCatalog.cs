using System.Collections.Generic;

namespace TocaLife.Content
{
    /// <summary>
    /// ゲームで使う全コンテンツ（アイテム/キャラ/ロケーション）の索引。
    /// key から定義を引けるようにしておくことで、セーブ復元やパレット表示が簡潔になる。
    /// </summary>
    public class ContentCatalog
    {
        public readonly List<ItemDefinition> Items = new();
        public readonly List<CharacterDefinition> Characters = new();
        public readonly List<LocationDefinition> Locations = new();

        readonly Dictionary<string, ItemDefinition> _itemByKey = new();
        readonly Dictionary<string, CharacterDefinition> _charByKey = new();
        readonly Dictionary<string, LocationDefinition> _locByKey = new();

        public void AddItem(ItemDefinition d) { Items.Add(d); _itemByKey[d.key] = d; }
        public void AddCharacter(CharacterDefinition d) { Characters.Add(d); _charByKey[d.key] = d; }
        public void AddLocation(LocationDefinition d) { Locations.Add(d); _locByKey[d.key] = d; }

        public ItemDefinition GetItem(string key) => _itemByKey.TryGetValue(key, out var v) ? v : null;
        public CharacterDefinition GetCharacter(string key) => _charByKey.TryGetValue(key, out var v) ? v : null;
        public LocationDefinition GetLocation(string key) => _locByKey.TryGetValue(key, out var v) ? v : null;
    }
}
