using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class IPSCropTool
{
    [MenuItem("Tools/Crop and Import User Icons")]
    public static void CropUserIcons()
    {
        string dir = @"C:\Users\Aryooo\.gemini\antigravity-ide\brain\09e4fade-88e8-45b6-819a-c813f065e252\";
        
        // 1. media__1782373775112.png (784x279) -> Pakaian, Bangunan, Senjata
        CropAndSaveClean(
            Path.Combine(dir, "media__1782373775112.png"), 
            new List<Vector2Int> { new Vector2Int(0, 234), new Vector2Int(234, 567), new Vector2Int(567, 784) }, 
            new string[] { "wb_pakaian", "wb_bangunan", "wb_senjata" }
        );
        
        // 2. media__1782373778532.png (555x251) -> Musik (Sambal), Tarian (Tenun)
        CropAndSaveClean(
            Path.Combine(dir, "media__1782373778532.png"), 
            new List<Vector2Int> { new Vector2Int(0, 260), new Vector2Int(260, 555) }, 
            new string[] { "wb_musik", "wb_tarian" }
        );
        
        // 3. media__1782373780896.png (281x233) -> Adat (3 Dancers)
        CropAndSaveClean(
            Path.Combine(dir, "media__1782373780896.png"), 
            new List<Vector2Int> { new Vector2Int(0, 281) }, 
            new string[] { "wb_adat" }
        );
        
        Debug.Log("Successfully cropped, keyed out background, and imported all 6 icons with solid white circles!");
    }

    private static void CropAndSaveClean(string srcPath, List<Vector2Int> slices, string[] names)
    {
        if (!File.Exists(srcPath))
        {
            Debug.LogError($"Source image not found: {srcPath}");
            return;
        }

        byte[] bytes = File.ReadAllBytes(srcPath);
        Texture2D srcTex = new Texture2D(2, 2);
        srcTex.LoadImage(bytes);

        int width = srcTex.width;
        int height = srcTex.height;
        string outputDir = "Assets/Assets/Game";
        Directory.CreateDirectory(outputDir);

        for (int j = 0; j < slices.Count; j++)
        {
            int startX = slices[j].x;
            int endX = slices[j].y;

            // Find bounding box of foreground pixels inside this section (ignoring checkerboard)
            int minX = endX, maxX = startX;
            int minY = height, maxY = 0;
            bool found = false;

            for (int y = 0; y < height; y++)
            {
                for (int x = startX; x < endX; x++)
                {
                    Color c = srcTex.GetPixel(x, y);
                    if (!IsCheckerboardColor(c)) // Foreground
                    {
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                        found = true;
                    }
                }
            }

            if (!found)
            {
                minX = startX;
                maxX = endX - 1;
                minY = 0;
                maxY = height - 1;
            }

            int w = (maxX - minX) + 1;
            int h = (maxY - minY) + 1;

            // Calculate diagonal to make sure circle covers the entire illustration
            float diagonal = Mathf.Sqrt(w * w + h * h);
            float circleDiameter = diagonal + 20f; // 10px margin around the furthest illustration points
            int sqSize = Mathf.CeilToInt(circleDiameter + 20f); // 10px padding around the circle

            Texture2D sqTex = new Texture2D(sqSize, sqSize, TextureFormat.RGBA32, false);
            float center = sqSize / 2f;
            float radius = circleDiameter / 2f;
            
            // Draw a solid white circle background
            for (int y = 0; y < sqSize; y++)
            {
                for (int x = 0; x < sqSize; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(radius - dist + 0.5f);
                    sqTex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            // Copy illustration into the center
            int destX = (sqSize - w) / 2;
            int destY = (sqSize - h) / 2;

            for (int cy = 0; cy < h; cy++)
            {
                for (int cx = 0; cx < w; cx++)
                {
                    int srcX = minX + cx;
                    int srcY = minY + cy;
                    int targetX = destX + cx;
                    int targetY = destY + cy;
                    
                    Color fgPixel = srcTex.GetPixel(srcX, srcY);
                    
                    // Only copy foreground pixels that are not part of the checkerboard background
                    if (!IsCheckerboardColor(fgPixel))
                    {
                        sqTex.SetPixel(targetX, targetY, fgPixel);
                    }
                }
            }
            sqTex.Apply();

            // Encode and save
            byte[] pngBytes = sqTex.EncodeToPNG();
            string destPath = Path.Combine(outputDir, names[j] + ".png");
            File.WriteAllBytes(destPath, pngBytes);
            UnityEngine.Object.DestroyImmediate(sqTex);

            // Import settings
            AssetDatabase.ImportAsset(destPath);
            TextureImporter importer = AssetImporter.GetAtPath(destPath) as TextureImporter;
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

        UnityEngine.Object.DestroyImmediate(srcTex);
    }

    private static bool IsCheckerboardColor(Color c)
    {
        // Check if pixel color matches typical gray/white checkerboard colors (grayscale and bright)
        float diff = Mathf.Abs(c.r - c.g) + Mathf.Abs(c.g - c.b);
        if (diff < 0.05f)
        {
            float val = (c.r + c.g + c.b) / 3f;
            if (val > 0.72f) return true;
        }
        return false;
    }
}
