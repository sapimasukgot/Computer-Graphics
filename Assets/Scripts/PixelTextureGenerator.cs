using UnityEngine;

public static class PixelTextureGenerator
{
    public static Texture2D CreateGrassTexture()
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "Pixel_Grass_Tex",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Repeat
        };

        Color c0 = new Color(0.22f, 0.44f, 0.20f);
        Color c1 = new Color(0.26f, 0.50f, 0.24f);
        Color c2 = new Color(0.19f, 0.38f, 0.17f);
        Color c3 = new Color(0.30f, 0.56f, 0.28f);

        Color[] pixels = new Color[size * size];
        Random.InitState(456);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float n1 = Mathf.PerlinNoise(x * 0.12f, y * 0.12f);
                float n2 = Mathf.PerlinNoise((x + 20) * 0.28f, (y + 20) * 0.28f);
                float combined = n1 * 0.7f + n2 * 0.3f;

                Color c = Color.Lerp(c2, c1, combined);
                if (combined > 0.65f) c = Color.Lerp(c, c3, 0.5f);
                else if (combined < 0.32f) c = Color.Lerp(c, c0, 0.6f);

                pixels[y * size + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    public static Texture2D CreateSoilTexture()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "Pixel_Soil_Tex",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Repeat
        };

        Color dark = new Color(0.20f, 0.13f, 0.10f);
        Color mid = new Color(0.27f, 0.17f, 0.13f);
        Color light = new Color(0.33f, 0.22f, 0.17f);

        Color[] pixels = new Color[size * size];
        Random.InitState(789);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.2f, y * 0.2f);
                Color c = Color.Lerp(dark, mid, n);
                if (Random.value < 0.08f) c = light;
                pixels[y * size + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    public static Texture2D CreateBarkTexture()
    {
        int w = 16;
        int h = 32;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            name = "Pixel_Bark_Tex",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Repeat
        };

        Color dark = new Color(0.22f, 0.14f, 0.10f);
        Color mid = new Color(0.34f, 0.22f, 0.16f);
        Color light = new Color(0.44f, 0.30f, 0.22f);

        Color[] pixels = new Color[w * h];
        Random.InitState(321);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float vNoise = Mathf.PerlinNoise(x * 0.5f, y * 0.15f);
                Color c = Color.Lerp(dark, mid, vNoise);
                if (vNoise > 0.65f) c = light;
                pixels[y * w + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    public static Texture2D CreatePineFoliageTexture(Color baseColor, Color shadeColor, Color tipColor)
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "Pixel_PineFoliage_Tex",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Repeat
        };

        Color[] pixels = new Color[size * size];
        Random.InitState(147);

        for (int y = 0; y < size; y++)
        {
            float v = (float)y / size;
            Color rowColor = Color.Lerp(shadeColor, baseColor, v);

            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.3f, y * 0.3f);
                Color c = Color.Lerp(rowColor, tipColor, n * v);
                if (v < 0.2f) c = shadeColor;
                pixels[y * size + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    public static Texture2D CreateMountainTexture()
    {
        int w = 32;
        int h = 64;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            name = "Pixel_Mountain_Tex",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        Color snowPeak = new Color(0.94f, 0.96f, 0.99f);
        Color snowShade = new Color(0.80f, 0.85f, 0.90f);
        Color rockHigh = new Color(0.35f, 0.44f, 0.50f);
        Color rockMid = new Color(0.24f, 0.32f, 0.38f);
        Color rockDark = new Color(0.16f, 0.22f, 0.28f);
        Color valley = new Color(0.18f, 0.28f, 0.22f);

        Color[] pixels = new Color[w * h];
        Random.InitState(852);

        for (int y = 0; y < h; y++)
        {
            float v = (float)y / h;

            for (int x = 0; x < w; x++)
            {
                float noise = Mathf.PerlinNoise(x * 0.25f, y * 0.15f);
                float adjustedV = v + (noise - 0.5f) * 0.15f;

                Color c;
                if (adjustedV > 0.72f)
                {
                    c = (noise > 0.5f) ? snowPeak : snowShade;
                }
                else if (adjustedV > 0.48f)
                {
                    c = Color.Lerp(rockMid, rockHigh, noise);
                }
                else if (adjustedV > 0.22f)
                {
                    c = Color.Lerp(rockDark, rockMid, noise);
                }
                else
                {
                    c = Color.Lerp(valley, rockDark, adjustedV / 0.22f);
                }

                pixels[y * w + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    private static Sprite cachedButtonSprite;

    public static Sprite CreatePixelButtonSprite()
    {
        if (cachedButtonSprite != null)
        {
            return cachedButtonSprite;
        }

        int size = 16;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "Pixel_Button_Border",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        Color[] pixels = new Color[size * size];

        Color darkOutline = new Color(0.12f, 0.12f, 0.14f, 1f);
        Color topHighlight = new Color(1f, 1f, 1f, 1f);
        Color botShadow = new Color(0.62f, 0.62f, 0.66f, 1f);
        Color centerFill = new Color(0.95f, 0.95f, 0.97f, 1f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // 1-pixel outer border
                if (x == 0 || x == size - 1 || y == 0 || y == size - 1)
                {
                    // Transparent notch at corners for classic pixel-art rounded bevel
                    if ((x == 0 && y == 0) || (x == 0 && y == size - 1) ||
                        (x == size - 1 && y == 0) || (x == size - 1 && y == size - 1))
                    {
                        pixels[y * size + x] = new Color(0f, 0f, 0f, 0f);
                    }
                    else
                    {
                        pixels[y * size + x] = darkOutline;
                    }
                }
                // Second pixel layer: corner reinforcement & outer bevel
                else if (x == 1 || x == size - 2 || y == 1 || y == size - 2)
                {
                    if ((x == 1 && y == 1) || (x == 1 && y == size - 2) ||
                        (x == size - 2 && y == 1) || (x == size - 2 && y == size - 2))
                    {
                        pixels[y * size + x] = darkOutline;
                    }
                    else if (y >= size - 3 || x <= 2)
                    {
                        pixels[y * size + x] = topHighlight;
                    }
                    else
                    {
                        pixels[y * size + x] = botShadow;
                    }
                }
                // Bevel layer (3rd pixel depth)
                else if (y >= size - 3 || x <= 2)
                {
                    pixels[y * size + x] = topHighlight;
                }
                else if (y <= 2 || x >= size - 3)
                {
                    pixels[y * size + x] = botShadow;
                }
                else
                {
                    pixels[y * size + x] = centerFill;
                }
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        cachedButtonSprite = Sprite.Create(
            tex,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(4, 4, 4, 4)
        );
        cachedButtonSprite.name = "PixelButtonSprite";
        return cachedButtonSprite;
    }
}
