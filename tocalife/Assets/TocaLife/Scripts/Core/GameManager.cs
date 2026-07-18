using System.Collections.Generic;
using TocaLife.Content;
using TocaLife.Entities;
using TocaLife.Interaction;
using TocaLife.Save;
using TocaLife.Util;
using UnityEngine;

namespace TocaLife.Core
{
    /// <summary>
    /// ワールドの中枢。コンテンツからキャラ/アイテムを生成し、相互作用とセーブを束ねる。
    /// 素材ゼロで動くよう、スプライトは ProceduralSprite で都度生成してキャッシュする。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public ContentCatalog Catalog { get; private set; }
        public LocationDefinition CurrentLocation { get; private set; }

        readonly List<Character> _characters = new();
        readonly List<DraggableItem> _items = new();

        readonly Dictionary<string, Sprite> _itemSprites = new();
        readonly Dictionary<string, Sprite> _charSprites = new();

        Transform _worldRoot;
        SpriteRenderer _background;
        SpriteRenderer _floor;
        bool _dirty;

        public IReadOnlyList<Character> Characters => _characters;

        public void Setup(ContentCatalog catalog, TouchInputManager input)
        {
            Catalog = catalog;
            _worldRoot = new GameObject("World").transform;
            input.ItemDropped += OnItemDropped;
        }

        // ---------------- ロケーション ----------------
        public void LoadLocation(LocationDefinition loc)
        {
            CurrentLocation = loc;

            if (_background == null)
            {
                _background = MakeSolidLayer("Background", SortingCounter.Background);
                _floor = MakeSolidLayer("Floor", SortingCounter.Floor);
            }
            var cam = Camera.main;
            float h = cam != null ? cam.orthographicSize * 2f : 10f;
            float w = h * (cam != null ? cam.aspect : 0.6f);

            _background.color = loc.backgroundColor;
            _background.transform.localScale = new Vector3(w + 2f, h + 2f, 1f);
            _background.transform.position = new Vector3(0, 0, 0);

            _floor.color = loc.floorColor;
            _floor.transform.localScale = new Vector3(w + 2f, h * 0.35f, 1f);
            _floor.transform.position = new Vector3(0, -h * 0.5f + h * 0.175f, 0);
        }

        static Sprite _unitSquare;
        static Sprite UnitSquare()
        {
            // 100px / 100 PPU = ちょうど 1 ワールドユニットの白い正方形。scale で正確に伸ばせる。
            if (_unitSquare == null) _unitSquare = ProceduralSprite.RoundedRect(100, 100, 0, Color.white);
            return _unitSquare;
        }

        SpriteRenderer MakeSolidLayer(string name, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_worldRoot, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = UnitSquare(); // 1x1 ユニット。transform.localScale で世界サイズを決める
            sr.sortingOrder = order;
            return sr;
        }

        // ---------------- 生成 ----------------
        public Character SpawnCharacter(CharacterDefinition def, Vector3 pos)
        {
            var go = new GameObject($"Char_{def.key}");
            go.transform.SetParent(_worldRoot, false);
            go.transform.position = pos;
            go.AddComponent<SpriteRenderer>();
            go.AddComponent<BoxCollider2D>();
            var c = go.AddComponent<Character>();
            c.Init(def, GetCharacterSprite(def));
            _characters.Add(c);
            MarkDirty();
            return c;
        }

        public DraggableItem SpawnItem(ItemDefinition def, Vector3 pos)
        {
            var go = new GameObject($"Item_{def.key}");
            go.transform.SetParent(_worldRoot, false);
            go.transform.position = pos;
            go.AddComponent<SpriteRenderer>();
            go.AddComponent<BoxCollider2D>();
            var item = go.AddComponent<DraggableItem>();
            item.Init(def, GetItemSprite(def));
            _items.Add(item);
            MarkDirty();
            return item;
        }

        Sprite GetItemSprite(ItemDefinition def)
        {
            if (_itemSprites.TryGetValue(def.key, out var s)) return s;
            s = def.shape == ShapeType.Circle
                ? ProceduralSprite.SolidCircle(def.pixelSize, def.color)
                : ProceduralSprite.RoundedRect(def.pixelSize, Mathf.RoundToInt(def.pixelSize * 0.85f), def.pixelSize / 5, def.color);
            _itemSprites[def.key] = s;
            return s;
        }

        Sprite GetCharacterSprite(CharacterDefinition def)
        {
            if (_charSprites.TryGetValue(def.key, out var s)) return s;
            s = ProceduralSprite.Humanoid(def.bodyColor, def.headColor);
            _charSprites[def.key] = s;
            return s;
        }

        // ---------------- 相互作用 ----------------
        void OnItemDropped(DraggableItem item)
        {
            var result = InteractionSystem.ResolveDrop(item);
            if (result == InteractionResult.Consumed)
                RemoveItem(item);
            MarkDirty();
        }

        void RemoveItem(DraggableItem item)
        {
            _items.Remove(item);
            if (item != null) Destroy(item.gameObject);
        }

        // ---------------- 既定シーン ----------------
        public void BuildDefaultScene()
        {
            var loc = Catalog.Locations.Count > 0 ? Catalog.Locations[0] : new LocationDefinition();
            LoadLocation(loc);

            float x = -2f;
            foreach (var cdef in Catalog.Characters)
            {
                SpawnCharacter(cdef, new Vector3(x, -1.2f, 0));
                x += 2.5f;
            }

            // アイテムを少しばらまく
            var seed = new[] { "apple", "ball", "book" };
            float ix = -2.5f;
            foreach (var key in seed)
            {
                var idef = Catalog.GetItem(key);
                if (idef != null) SpawnItem(idef, new Vector3(ix, 1.5f, 0));
                ix += 2.0f;
            }
        }

        // ---------------- セーブ ----------------
        void MarkDirty() => _dirty = true;

        public void AutosaveIfDirty()
        {
            if (!_dirty) return;
            SaveSystem.Save(CaptureState());
            _dirty = false;
        }

        public void SaveNow() => SaveSystem.Save(CaptureState());

        public SceneStateData CaptureState()
        {
            var data = new SceneStateData { locationKey = CurrentLocation?.key };
            foreach (var c in _characters)
            {
                data.characters.Add(new CharacterState
                {
                    defKey = c.DefKey,
                    x = c.transform.position.x, y = c.transform.position.y,
                    sortingOrder = c.Renderer.sortingOrder
                });
            }
            foreach (var it in _items)
            {
                int heldIdx = it.HeldBy != null ? _characters.IndexOf(it.HeldBy) : -1;
                data.items.Add(new ItemState
                {
                    defKey = it.DefKey,
                    x = it.transform.position.x, y = it.transform.position.y,
                    sortingOrder = it.Renderer.sortingOrder,
                    heldByCharacterIndex = heldIdx
                });
            }
            return data;
        }

        public bool RestoreState(SceneStateData data)
        {
            if (data == null) return false;

            var loc = Catalog.GetLocation(data.locationKey) ??
                      (Catalog.Locations.Count > 0 ? Catalog.Locations[0] : new LocationDefinition());
            LoadLocation(loc);

            var spawnedChars = new List<Character>();
            foreach (var cs in data.characters)
            {
                var cdef = Catalog.GetCharacter(cs.defKey);
                if (cdef == null) continue;
                var c = SpawnCharacter(cdef, new Vector3(cs.x, cs.y, 0));
                c.Renderer.sortingOrder = cs.sortingOrder;
                spawnedChars.Add(c);
            }

            foreach (var it in data.items)
            {
                var idef = Catalog.GetItem(it.defKey);
                if (idef == null) continue;
                var item = SpawnItem(idef, new Vector3(it.x, it.y, 0));
                item.Renderer.sortingOrder = it.sortingOrder;
                if (it.heldByCharacterIndex >= 0 && it.heldByCharacterIndex < spawnedChars.Count)
                    spawnedChars[it.heldByCharacterIndex].Hold(item);
            }
            _dirty = false;
            return true;
        }

        public void ClearWorld()
        {
            foreach (var c in _characters) if (c != null) Destroy(c.gameObject);
            foreach (var i in _items) if (i != null) Destroy(i.gameObject);
            _characters.Clear();
            _items.Clear();
        }

        void OnApplicationPause(bool paused) { if (paused) AutosaveIfDirty(); }
        void OnApplicationQuit() => AutosaveIfDirty();
    }
}
