using UnityEngine;

/// <summary>
/// Arany érme sprite generátor (procedurális).
/// </summary>
public static class GoldCoinTexture
{
    private static Sprite _cached;

    /// <summary>Létrehozza (vagy cache-ből visszaadja) az arany érme sprite-ot.</summary>
    public static Sprite Create()
    {
        if (_cached != null) return _cached;

        int size = 32;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        float cx = size / 2f - 0.5f;
        float cy = size / 2f - 0.5f;
        float r  = size / 2f - 1f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - cx;
                float dy = y - cy;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist <= r)
                {
                    // Arany szín árnyalattal
                    float t = 1f - (dist / r);
                    float bright = 0.75f + 0.25f * t;
                    tex.SetPixel(x, y, new Color(bright, bright * 0.8f, 0f, 1f));
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }

        tex.Apply();

        _cached = Sprite.Create(
            tex,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            size
        );

        return _cached;
    }
}
