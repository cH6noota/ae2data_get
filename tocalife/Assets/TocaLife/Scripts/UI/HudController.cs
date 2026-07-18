using TocaLife.Content;
using TocaLife.Core;
using UnityEngine;
using UnityEngine.UI;

namespace TocaLife.UI
{
    /// <summary>
    /// ランタイム生成の簡易HUD：下部にアイテムパレット、上部にセーブ/リセット。
    /// 素材なしで機能確認できるよう uGUI をコードで組み立てる（本番はプレハブ化推奨）。
    /// </summary>
    public class HudController : MonoBehaviour
    {
        GameManager _game;
        Camera _cam;
        Font _font;

        public void Build(GameManager game, Camera cam)
        {
            _game = game;
            _cam = cam;
            _font = SafeFont();

            var canvasGo = new GameObject("HUD_Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            BuildPalette(canvas.transform);
            BuildTopButtons(canvas.transform);
        }

        void BuildPalette(Transform parent)
        {
            var bar = NewRect("Palette", parent);
            bar.anchorMin = new Vector2(0, 0);
            bar.anchorMax = new Vector2(1, 0);
            bar.pivot = new Vector2(0.5f, 0);
            bar.anchoredPosition = new Vector2(0, 0);
            bar.sizeDelta = new Vector2(0, 190);

            var bg = bar.gameObject.AddComponent<Image>();
            bg.color = new Color(1, 1, 1, 0.85f);

            var layout = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(24, 24, 20, 20);
            layout.spacing = 16;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            foreach (var def in _game.Catalog.Items)
            {
                var captured = def;
                MakePaletteButton(bar, captured);
            }
        }

        void MakePaletteButton(RectTransform parent, ItemDefinition def)
        {
            var go = new GameObject($"Btn_{def.key}", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(130, 150);

            var img = go.AddComponent<Image>();
            img.color = def.color;

            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => SpawnFromPalette(def));

            AddLabel(rt, def.displayName, 26, new Vector2(0, -0.02f));
        }

        void SpawnFromPalette(ItemDefinition def)
        {
            var vp = new Vector3(0.5f, 0.68f, Mathf.Abs(_cam.transform.position.z));
            var world = _cam.ViewportToWorldPoint(vp);
            world.z = 0f;
            // 少しずつずらして重ならないように
            world.x += Random01(def.key) * 1.6f - 0.8f;
            _game.SpawnItem(def, world);
        }

        void BuildTopButtons(Transform parent)
        {
            var save = MakeActionButton(parent, "セーブ", new Vector2(-150, -40));
            save.onClick.AddListener(() => _game.SaveNow());

            var reset = MakeActionButton(parent, "リセット", new Vector2(-150, -180));
            reset.onClick.AddListener(ResetWorld);
        }

        Button MakeActionButton(Transform parent, string label, Vector2 anchoredPos)
        {
            var rt = NewRect($"Action_{label}", parent);
            rt.anchorMin = new Vector2(1, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(1, 1);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(240, 110);

            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(0.15f, 0.18f, 0.22f, 0.9f);
            var btn = rt.gameObject.AddComponent<Button>();

            AddLabel(rt, label, 36, Vector2.zero, Color.white);
            return btn;
        }

        void ResetWorld()
        {
            _game.ClearWorld();
            TocaLife.Save.SaveSystem.Delete();
            _game.BuildDefaultScene();
        }

        // ---- helpers ----
        void AddLabel(RectTransform parent, string text, int size, Vector2 offsetNorm, Color? color = null)
        {
            var go = new GameObject("Label", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            rt.anchoredPosition = new Vector2(offsetNorm.x * rt.rect.width, offsetNorm.y * rt.rect.height);

            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = _font;
            t.fontSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color ?? Color.black;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        static float Random01(string key)
        {
            int h = 17;
            foreach (var ch in key) h = h * 31 + ch;
            return (Mathf.Abs(h) % 1000) / 1000f;
        }

        static Font SafeFont()
        {
            Font f = null;
            try { f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
            if (f == null) { try { f = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { } }
            return f;
        }
    }
}
