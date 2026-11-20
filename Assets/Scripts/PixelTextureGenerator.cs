using UnityEngine;

/// <summary>
/// Generates authentic retro pixel-art textures procedurally with point filtering and dithering.
/// </summary>
public static class PixelTextureGenerator
{
    /// <summary>
    /// Creates a pixel-art grass meadow texture with subtle blade details.
    /// </summary>
    public static Texture2D CreateGrassTexture()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "Pixel_Grass_Tex",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Repeat
        };

        Color baseGreen = new Color(0.24f, 0.48f, 0.22f);
        Color darkGreen = new Color(0.18f, 0.38f, 0.16f);
        Color lightGreen = new Color(0.31f, 0.58f, 0.28f);
        Color highlightGreen = new Color(0.38f, 0.68f, 0.34f);

        Color[] pixels = new Color[size * size];

        // Seeded random for consistent, charming pattern
        Random.InitState(1234);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float noise = Mathf.PerlinNoise(x * 0.25f, y * 0.25f);
                Color c = (noise > 0.55f) ? lightGreen : ((noise < 0.38f) ? darkGreen : baseGreen);

                // Add occasional pixel grass blade speckles
                if (Random.value < 0.08f)
                {
                    c = highlightGreen;
                }
                else if (Random.value < 0.06f)
                {
                    c = darkGreen;
                }

                pixels[y * size + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    /// <summary>
    /// Creates rich tilled soil texture for the planting plot.
    /// </summary>
    public static Texture2D CreateSoilTexture()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "Pixel_Soil_Tex",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Repeat
        };

        Color darkBrown = new Color(0.20f, 0.12f, 0.09f);
        Color midBrown = new Color(0.28f, 0.17f, 0.13f);
        Color lightBrown = new Color(0.35f, 0.22f, 0.17f);

        Color[] pixels = new Color[size * size];
        Random.InitState(5678);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.3f, y * 0.3f);
                Color c = (n > 0.5f) ? midBrown : darkBrown;
                if (Random.value < 0.07f) c = lightBrown;
                pixels[y * size + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    /// <summary>
    /// Creates pixel-art wood bark texture with vertical grain.
    /// </summary>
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

        Color darkBark = new Color(0.22f, 0.14f, 0.10f);
        Color midBark = new Color(0.32f, 0.20f, 0.15f);
        Color lightBark = new Color(0.42f, 0.28f, 0.20f);

        Color[] pixels = new Color[w * h];
        Random.InitState(999);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // Vertical grain lines
                bool isGrainLine = (x % 4 == 0) || ((x + 2) % 6 == 0 && (y % 5 != 0));
                Color c = isGrainLine ? darkBark : midBark;

                if (!isGrainLine && Random.value < 0.12f)
                {
                    c = lightBark;
                }

                pixels[y * w + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    /// <summary>
    /// Creates lush evergreen pine needle foliage texture with shaded fringes.
    /// </summary>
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
        Random.InitState(4321);

        for (int y = 0; y < size; y++)
        {
            float vRatio = (float)y / size; // 0 at bottom, 1 at top
            Color rowBase = Color.Lerp(shadeColor, baseColor, vRatio);

            for (int x = 0; x < size; x++)
            {
                Color c = rowBase;

                // Needle fringe speckling
                float needleNoise = Mathf.PerlinNoise(x * 0.4f, y * 0.4f);
                if (needleNoise > 0.6f && vRatio > 0.4f)
                {
                    c = Color.Lerp(c, tipColor, 0.6f);
                }
                else if (vRatio < 0.25f)
                {
                    c = shadeColor;
                }

                pixels[y * size + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    /// <summary>
    /// Creates alpine mountain texture with natural pixel-art dithering between snowy peak and slate rock.
    /// </summary>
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

        Color snowColor = new Color(0.93f, 0.96f, 0.99f);
        Color snowShadow = new Color(0.78f, 0.84f, 0.90f);
        Color rockLight = new Color(0.32f, 0.42f, 0.48f);
        Color rockMid = new Color(0.24f, 0.32f, 0.38f);
        Color rockDark = new Color(0.16f, 0.22f, 0.27f);
        Color valleyPine = new Color(0.14f, 0.24f, 0.18f);

        Color[] pixels = new Color[w * h];
        Random.InitState(777);

        for (int y = 0; y < h; y++)
        {
            float heightRatio = (float)y / h; // 0 = valley, 1 = peak

            for (int x = 0; x < w; x++)
            {
                Color c;
                bool dither = ((x + y) % 2 == 0);

                if (heightRatio > 0.78f)
                {
                    // Pure alpine snow peak
                    c = (dither && heightRatio < 0.88f) ? snowShadow : snowColor;
                }
                else if (heightRatio > 0.62f)
                {
                    // Dithered snow melting into rock
                    float t = (heightRatio - 0.62f) / 0.16f;
                    c = (dither || Random.value < t) ? snowShadow : rockLight;
                }
                else if (heightRatio > 0.28f)
                {
                    // Rocky mountain strata
                    float rockNoise = Mathf.PerlinNoise(x * 0.3f, y * 0.2f);
                    c = (rockNoise > 0.55f) ? rockLight : ((rockNoise < 0.35f) ? rockDark : rockMid);
                }
                else
                {
                    // Foothill fading into pine green
                    c = dither ? rockDark : valleyPine;
                }

                pixels[y * w + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }
}

