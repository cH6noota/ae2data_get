using UnityEngine;

namespace TocaLife.Util
{
    /// <summary>
    /// バイナリ素材ゼロでも動くように、単純な図形スプライトをコードで生成する。
    /// 本番アートに差し替える前提のプレースホルダ。
    /// </summary>
    public static class ProceduralSprite
    {
        public const float PixelsPerUnit = 100f;

        public static Sprite SolidCircle(int size, Color color)
        {
            var tex = NewTexture(size, size);
            float r = size * 0.5f;
            var c = new Vector2(r, r);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), c);
                tex.SetPixel(x, y, d <= r ? color : Color.clear);
            }
            return Bake(tex);
        }

        public static Sprite RoundedRect(int w, int h, int radius, Color color)
        {
            var tex = NewTexture(w, h);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                tex.SetPixel(x, y, InsideRoundedRect(x, y, w, h, radius) ? color : Color.clear);
            return Bake(tex);
        }

        /// <summary>頭(円)+胴(角丸)の簡易ヒューマノイド。キャラのプレースホルダ。</summary>
        public static Sprite Humanoid(Color bodyColor, Color headColor)
        {
            int w = 120, h = 200;
            var tex = NewTexture(w, h);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                tex.SetPixel(x, y, Color.clear);

            // 胴体（下 65%）
            int bodyH = Mathf.RoundToInt(h * 0.62f);
            for (int y = 0; y < bodyH; y++)
            for (int x = 0; x < w; x++)
                if (InsideRoundedRect(x, y, w, bodyH, 36))
                    tex.SetPixel(x, y, bodyColor);

            // 頭（上部の円）
            float headR = w * 0.42f;
            var headC = new Vector2(w * 0.5f, bodyH + headR * 0.7f);
            for (int y = bodyH; y < h; y++)
            for (int x = 0; x < w; x++)
                if (Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), headC) <= headR)
                    tex.SetPixel(x, y, headColor);

            return Bake(tex);
        }

        static bool InsideRoundedRect(int x, int y, int w, int h, int radius)
        {
            radius = Mathf.Min(radius, Mathf.Min(w, h) / 2);
            int minx = radius, maxx = w - radius, miny = radius, maxy = h - radius;
            if (x >= minx && x <= maxx) return y >= 0 && y < h;
            if (y >= miny && y <= maxy) return x >= 0 && x < w;
            // 角
            var corner = new Vector2(
                x < minx ? minx : maxx,
                y < miny ? miny : maxy);
            return Vector2.Distance(new Vector2(x, y), corner) <= radius;
        }

        static Texture2D NewTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            return tex;
        }

        static Sprite Bake(Texture2D tex)
        {
            tex.Apply();
            return Sprite.Create(tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                PixelsPerUnit);
        }
    }
}
