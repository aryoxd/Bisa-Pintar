using UnityEngine;
using UnityEditor;
using System.IO;

public class SDFIconGenerator
{
    [MenuItem("Tools/Generate Beautiful SDF Icons")]
    public static void GenerateIcons()
    {
        string outputDir = "Assets/Assets/Game";
        Directory.CreateDirectory(outputDir);

        string[] names = {
            "wb_pakaian", "wb_bangunan", "wb_senjata",
            "wb_musik", "wb_tarian", "wb_adat"
        };

        for (int j = 0; j < names.Length; j++)
        {
            Texture2D tex = GenerateSDFIcon(j);
            byte[] bytes = tex.EncodeToPNG();
            string path = Path.Combine(outputDir, names[j] + ".png");
            File.WriteAllBytes(path, bytes);
            UnityEngine.Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.SaveAndReimport();
            }
        }

        Debug.Log("Beautiful SDF Icons generated successfully!");
    }

    private static Texture2D GenerateSDFIcon(int index)
    {
        int res = 256;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[res * res];

        Color badgeColor = GetBadgeColor(index);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float u = (x - res / 2f) / (res / 2f);
                float v = (y - res / 2f) / (res / 2f);
                Vector2 p = new Vector2(u, v);

                // Draw background circular badge
                float dBadge = sdCircle(p, 0.90f);
                float badgeAlpha = SmoothStep(2.5f / res, 0f, dBadge);

                // Draw illustration shape
                float dIllustration = EvaluateSDF(p, index);
                float shapeAlpha = SmoothStep(2.5f / res, 0f, dIllustration);

                // Combine layers
                Color result = Color.Lerp(Color.clear, badgeColor, badgeAlpha);
                // The illustration is painted in white over the badge
                result = Color.Lerp(result, Color.white, shapeAlpha * badgeAlpha);

                pixels[y * res + x] = result;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    private static Color GetBadgeColor(int index)
    {
        switch (index)
        {
            case 0: return new Color(0.98f, 0.38f, 0.48f, 1f); // Pakaian (Pink-Red #FA627B)
            case 1: return new Color(0.23f, 0.29f, 0.46f, 1f); // Bangunan (Dark Blue #3A4A76)
            case 2: return new Color(0.49f, 0.23f, 0.10f, 1f); // Senjata (Brown #7E3A1A)
            case 3: return new Color(0.27f, 0.70f, 0.77f, 1f); // Musik (Cyan #46B3C5)
            case 4: return new Color(0.93f, 0.65f, 0.13f, 1f); // Tarian (Gold/Orange #EDA521)
            case 5: return new Color(0.87f, 0.37f, 0.20f, 1f); // Adat (Orange-Red #DE5F32)
            default: return Color.gray;
        }
    }

    private static float EvaluateSDF(Vector2 p, int index)
    {
        switch (index)
        {
            case 0: return EvaluateSDF_Pakaian(p);
            case 1: return EvaluateSDF_Bangunan(p);
            case 2: return EvaluateSDF_Senjata(p);
            case 3: return EvaluateSDF_Musik(p);
            case 4: return EvaluateSDF_Tarian(p);
            case 5: return EvaluateSDF_Adat(p);
            default: return 1.0f;
        }
    }

    // --- 1. Pakaian (Clothes) ---
    private static float EvaluateSDF_Pakaian(Vector2 p)
    {
        Vector2 pBody = p - new Vector2(0f, 0.05f);
        float dBody = sdRoundBox(pBody, new Vector2(0.28f, 0.26f), new Vector4(0.04f, 0.04f, 0.04f, 0.04f));
        
        float dCollar = sdCircle(p - new Vector2(0f, 0.32f), 0.12f);
        dBody = Mathf.Max(dBody, -dCollar);
        
        float dSleeveL = sdSegment(p, new Vector2(-0.25f, 0.22f), new Vector2(-0.48f, 0.05f)) - 0.07f;
        float dSleeveR = sdSegment(p, new Vector2(0.25f, 0.22f), new Vector2(0.48f, 0.05f)) - 0.07f;
        
        float dUpper = Mathf.Min(dBody, Mathf.Min(dSleeveL, dSleeveR));
        
        float dBelt = sdSegment(p, new Vector2(-0.28f, -0.1f), new Vector2(0.28f, -0.1f)) - 0.025f;
        dUpper = Mathf.Min(dUpper, dBelt);
        
        Vector2 pSkirt = p - new Vector2(0f, -0.34f);
        float dSkirt = sdRoundBox(pSkirt, new Vector2(0.24f, 0.18f), new Vector4(0.02f, 0.02f, 0.02f, 0.02f));
        
        float dClothes = Mathf.Min(dUpper, dSkirt);
        
        float dSeam = sdSegment(p, new Vector2(0f, 0.2f), new Vector2(0f, -0.08f)) - 0.012f;
        dClothes = Mathf.Max(dClothes, -dSeam);
        
        return dClothes;
    }

    // --- 2. Bangunan (Candi) ---
    private static float EvaluateSDF_Bangunan(Vector2 p)
    {
        float dBase1 = sdRoundBox(p - new Vector2(0f, -0.45f), new Vector2(0.55f, 0.07f), new Vector4(0.01f, 0.01f, 0.01f, 0.01f));
        float dBase2 = sdRoundBox(p - new Vector2(0f, -0.32f), new Vector2(0.45f, 0.07f), new Vector4(0.01f, 0.01f, 0.01f, 0.01f));
        float dBase3 = sdRoundBox(p - new Vector2(0f, -0.19f), new Vector2(0.35f, 0.07f), new Vector4(0.01f, 0.01f, 0.01f, 0.01f));
        
        Vector2 pStupa = p - new Vector2(0f, -0.03f);
        float dDome = sdRoundBox(pStupa, new Vector2(0.16f, 0.11f), new Vector4(0.08f, 0.08f, 0.02f, 0.02f));
        float dSpire = sdSegment(p, new Vector2(0f, 0.08f), new Vector2(0f, 0.42f)) - 0.022f;
        float dStupa = Mathf.Min(dDome, dSpire);
        
        float dSmallL = sdRoundBox(p - new Vector2(-0.22f, -0.09f), new Vector2(0.07f, 0.06f), new Vector4(0.03f, 0.03f, 0.01f, 0.01f));
        float dSmallLSpire = sdSegment(p, new Vector2(-0.22f, -0.03f), new Vector2(-0.22f, 0.15f)) - 0.012f;
        float dStupaL = Mathf.Min(dSmallL, dSmallLSpire);
        
        float dSmallR = sdRoundBox(p - new Vector2(0.22f, -0.09f), new Vector2(0.07f, 0.06f), new Vector4(0.03f, 0.03f, 0.01f, 0.01f));
        float dSmallRSpire = sdSegment(p, new Vector2(0.22f, -0.03f), new Vector2(0.22f, 0.15f)) - 0.012f;
        float dStupaR = Mathf.Min(dSmallR, dSmallRSpire);
        
        return Mathf.Min(dBase1, Mathf.Min(dBase2, Mathf.Min(dBase3, Mathf.Min(dStupa, Mathf.Min(dStupaL, dStupaR)))));
    }

    // --- 3. Senjata (Keris) ---
    private static float EvaluateSDF_Senjata(Vector2 p)
    {
        Vector2 sStart = new Vector2(-0.35f, 0.35f);
        Vector2 sEnd = new Vector2(0.35f, -0.35f);
        float dSheathBody = sdSegment(p, sStart, sEnd) - 0.035f;
        
        Vector2 pSheathHead = Rotate(p - sStart, -45f);
        float dSheathHead = sdRoundBox(pSheathHead, new Vector2(0.12f, 0.06f), new Vector4(0.02f, 0.02f, 0.02f, 0.02f));
        float dSheath = Mathf.Min(dSheathBody, dSheathHead);
        
        Vector2 kStart = new Vector2(-0.25f, -0.25f);
        Vector2 kEnd = new Vector2(0.35f, 0.35f);
        Vector2 kDir = (kEnd - kStart).normalized;
        float len = (kEnd - kStart).magnitude;
        Vector2 v = p - kStart;
        float t = Mathf.Clamp01(Vector2.Dot(v, kDir) / len);
        Vector2 projPt = kStart + kDir * t * len;
        
        float wave = 0.022f * Mathf.Sin(t * 22f) * (1.0f - t);
        float thickness = Mathf.Lerp(0.045f, 0.008f, t) + wave;
        float dBlade = (p - projPt).magnitude - thickness;
        
        Vector2 pGuard = Rotate(p - kStart, 45f);
        float dGuard = sdRoundBox(pGuard, new Vector2(0.09f, 0.03f), new Vector4(0.008f, 0.008f, 0.008f, 0.008f));
        
        Vector2 hStart = kStart;
        Vector2 hEnd = kStart - kDir * 0.18f;
        float dHandle = sdSegment(p, hStart, hEnd) - 0.03f;
        
        float dKris = Mathf.Min(dBlade, Mathf.Min(dGuard, dHandle));
        
        return Mathf.Min(dSheath, dKris);
    }

    // --- 4. Musik (Headphones & Notes) ---
    private static float EvaluateSDF_Musik(Vector2 p)
    {
        float dCircle = sdCircle(p - new Vector2(0f, 0.02f), 0.36f);
        float dBand = Mathf.Abs(dCircle) - 0.038f;
        dBand = Mathf.Max(dBand, -p.y + 0.02f);
        
        float dCupL = sdRoundBox(p - new Vector2(-0.36f, -0.06f), new Vector2(0.06f, 0.11f), new Vector4(0.025f, 0.025f, 0.025f, 0.025f));
        float dCupR = sdRoundBox(p - new Vector2(0.36f, -0.06f), new Vector2(0.06f, 0.11f), new Vector4(0.025f, 0.025f, 0.025f, 0.025f));
        
        float dHeadphones = Mathf.Min(dBand, Mathf.Min(dCupL, dCupR));
        
        Vector2 noteOffset = new Vector2(-0.06f, -0.15f);
        float dNoteHead1 = sdCircle(p - noteOffset, 0.055f);
        float dNoteHead2 = sdCircle(p - (noteOffset + new Vector2(0.18f, 0.04f)), 0.055f);
        
        float dStem1 = sdSegment(p, noteOffset + new Vector2(0.045f, 0f), noteOffset + new Vector2(0.045f, 0.22f)) - 0.012f;
        float dStem2 = sdSegment(p, noteOffset + new Vector2(0.225f, 0.04f), noteOffset + new Vector2(0.225f, 0.26f)) - 0.012f;
        
        float dBridge = sdSegment(p, noteOffset + new Vector2(0.045f, 0.22f), noteOffset + new Vector2(0.225f, 0.26f)) - 0.022f;
        
        float dNotes = Mathf.Min(dNoteHead1, Mathf.Min(dNoteHead2, Mathf.Min(dStem1, Mathf.Min(dStem2, dBridge))));
        
        float dSmallHead = sdCircle(p - new Vector2(0.2f, 0.26f), 0.04f);
        float dSmallStem = sdSegment(p, new Vector2(0.235f, 0.26f), new Vector2(0.235f, 0.38f)) - 0.009f;
        float dSmallFlag = sdSegment(p, new Vector2(0.235f, 0.38f), new Vector2(0.29f, 0.34f)) - 0.012f;
        float dSmallNote = Mathf.Min(dSmallHead, Mathf.Min(dSmallStem, dSmallFlag));
        
        return Mathf.Min(dHeadphones, Mathf.Min(dNotes, dSmallNote));
    }

    // --- 5. Tarian (Dancer Silhouette) ---
    private static float EvaluateSDF_Tarian(Vector2 p)
    {
        float dHead = sdCircle(p - new Vector2(0f, 0.32f), 0.085f);
        
        float dTorso = sdRoundBox(p - new Vector2(0f, 0.05f), new Vector2(0.1f, 0.18f), new Vector4(0.05f, 0.05f, 0.02f, 0.02f));
        
        float dSkirt = sdTriangle(p, new Vector2(-0.1f, -0.08f), new Vector2(-0.32f, -0.48f), new Vector2(0.32f, -0.48f));
        
        float dArmL1 = sdSegment(p, new Vector2(-0.08f, 0.14f), new Vector2(-0.24f, 0.22f)) - 0.024f;
        float dArmL2 = sdSegment(p, new Vector2(-0.24f, 0.22f), new Vector2(-0.32f, 0.36f)) - 0.02f;
        float dArmL = Mathf.Min(dArmL1, dArmL2);
        
        float dArmR1 = sdSegment(p, new Vector2(0.08f, 0.14f), new Vector2(0.24f, 0.08f)) - 0.024f;
        float dArmR2 = sdSegment(p, new Vector2(0.24f, 0.08f), new Vector2(0.34f, -0.06f)) - 0.02f;
        float dFan = sdRoundBox(p - new Vector2(0.34f, -0.06f), new Vector2(0.06f, 0.06f), new Vector4(0.04f, 0.04f, 0.01f, 0.01f));
        float dArmR = Mathf.Min(dArmR1, Mathf.Min(dArmR2, dFan));
        
        float dCrownBase = sdSegment(p, new Vector2(-0.1f, 0.38f), new Vector2(0.1f, 0.38f)) - 0.015f;
        float dSpike1 = sdTriangle(p, new Vector2(-0.07f, 0.39f), new Vector2(-0.09f, 0.48f), new Vector2(-0.03f, 0.4f));
        float dSpike2 = sdTriangle(p, new Vector2(-0.03f, 0.4f), new Vector2(0f, 0.52f), new Vector2(0.03f, 0.4f));
        float dSpike3 = sdTriangle(p, new Vector2(0.03f, 0.4f), new Vector2(0.09f, 0.48f), new Vector2(0.07f, 0.39f));
        float dCrown = Mathf.Min(dCrownBase, Mathf.Min(dSpike1, Mathf.Min(dSpike2, dSpike3)));
        
        return Mathf.Min(dHead, Mathf.Min(dTorso, Mathf.Min(dSkirt, Mathf.Min(dArmL, Mathf.Min(dArmR, dCrown)))));
    }

    // --- 6. Adat (Traditional House) ---
    private static float EvaluateSDF_Adat(Vector2 p)
    {
        float dWall = sdRoundBox(p - new Vector2(0f, -0.18f), new Vector2(0.28f, 0.16f), new Vector4(0.01f, 0.01f, 0.01f, 0.01f));
        
        float dStilt1 = sdSegment(p, new Vector2(-0.22f, -0.34f), new Vector2(-0.22f, -0.52f)) - 0.016f;
        float dStilt2 = sdSegment(p, new Vector2(-0.07f, -0.34f), new Vector2(-0.07f, -0.52f)) - 0.016f;
        float dStilt3 = sdSegment(p, new Vector2(0.07f, -0.34f), new Vector2(0.07f, -0.52f)) - 0.016f;
        float dStilt4 = sdSegment(p, new Vector2(0.22f, -0.34f), new Vector2(0.22f, -0.52f)) - 0.016f;
        float dStilts = Mathf.Min(dStilt1, Mathf.Min(dStilt2, Mathf.Min(dStilt3, dStilt4)));
        
        Vector2 r0 = new Vector2(-0.52f, 0.32f);
        Vector2 r1 = new Vector2(-0.26f, 0.11f);
        Vector2 r2 = new Vector2(0.0f, 0.04f);
        Vector2 r3 = new Vector2(0.26f, 0.11f);
        Vector2 r4 = new Vector2(0.52f, 0.32f);
        
        float dSeg1 = sdSegment(p, r0, r1) - 0.065f;
        float dSeg2 = sdSegment(p, r1, r2) - 0.065f;
        float dSeg3 = sdSegment(p, r2, r3) - 0.065f;
        float dSeg4 = sdSegment(p, r3, r4) - 0.065f;
        float dRoofMain = Mathf.Min(dSeg1, Mathf.Min(dSeg2, Mathf.Min(dSeg3, dSeg4)));
        
        float dSpireL = sdSegment(p, r0, r0 + new Vector2(-0.08f, 0.12f)) - 0.024f;
        float dSpireR = sdSegment(p, r4, r4 + new Vector2(0.08f, 0.12f)) - 0.024f;
        
        float dGable = sdTriangle(p, new Vector2(-0.26f, 0.08f), new Vector2(0f, 0.04f), new Vector2(0.26f, 0.08f));
        
        float dRoof = Mathf.Min(dRoofMain, Mathf.Min(dSpireL, Mathf.Min(dSpireR, dGable)));
        
        return Mathf.Min(dWall, Mathf.Min(dStilts, dRoof));
    }

    // --- Helper Functions ---
    private static float sdCircle(Vector2 p, float r)
    {
        return p.magnitude - r;
    }

    private static float sdSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 pa = p - a, ba = b - a;
        float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Vector2.Dot(ba, ba));
        return (pa - ba * h).magnitude;
    }

    private static float sdRoundBox(Vector2 p, Vector2 b, Vector4 r)
    {
        Vector2 q = new Vector2(Mathf.Abs(p.x) - b.x + r.x, Mathf.Abs(p.y) - b.y + r.x);
        return Vector2.Max(q, Vector2.zero).magnitude - r.x + Mathf.Min(Mathf.Max(q.x, q.y), 0.0f);
    }

    private static float sdTriangle(Vector2 p, Vector2 p0, Vector2 p1, Vector2 p2)
    {
        Vector2 e0 = p1 - p0, e1 = p2 - p1, e2 = p0 - p2;
        Vector2 v0 = p - p0, v1 = p - p1, v2 = p - p2;
        Vector2 pq0 = v0 - e0 * Mathf.Clamp01(Vector2.Dot(v0, e0) / Vector2.Dot(e0, e0));
        Vector2 pq1 = v1 - e1 * Mathf.Clamp01(Vector2.Dot(v1, e1) / Vector2.Dot(e1, e1));
        Vector2 pq2 = v2 - e2 * Mathf.Clamp01(Vector2.Dot(v2, e2) / Vector2.Dot(e2, e2));
        float s = Mathf.Sign(e0.x * e2.y - e0.y * e2.x);
        Vector2 d = Vector2.Min(Vector2.Min(new Vector2(Vector2.Dot(pq0, pq0), s * (v0.x * e0.y - v0.y * e0.x)),
                                            new Vector2(Vector2.Dot(pq1, pq1), s * (v1.x * e1.y - v1.y * e1.x))),
                                 new Vector2(Vector2.Dot(pq2, pq2), s * (v2.x * e2.y - v2.y * e2.x)));
        return -Mathf.Sqrt(d.x) * Mathf.Sign(d.y);
    }

    private static Vector2 Rotate(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
    }

    private static float SmoothStep(float edge0, float edge1, float x)
    {
        float t = Mathf.Clamp01((x - edge0) / (edge1 - edge0));
        return t * t * (3f - 2f * t);
    }
}
