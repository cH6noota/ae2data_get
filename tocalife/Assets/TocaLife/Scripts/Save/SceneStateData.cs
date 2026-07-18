using System;
using System.Collections.Generic;

namespace TocaLife.Save
{
    /// <summary>シーンの保存形式（JsonUtility でシリアライズ可能なプレーンデータ）。</summary>
    [Serializable]
    public class SceneStateData
    {
        public string locationKey;
        public List<CharacterState> characters = new();
        public List<ItemState> items = new();
    }

    [Serializable]
    public class CharacterState
    {
        public string defKey;
        public float x, y;
        public int sortingOrder;
    }

    [Serializable]
    public class ItemState
    {
        public string defKey;
        public float x, y;
        public int sortingOrder;
        public int heldByCharacterIndex = -1; // -1 = 手に持たれていない
    }
}
