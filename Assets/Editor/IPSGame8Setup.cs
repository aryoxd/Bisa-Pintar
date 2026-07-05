using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using TMPro;

public class IPSGame8Setup
{
    [MenuItem("Tools/Setup IPS Game 8 Refactored")]
    public static void SetupGame8()
    {
        string scenePath = "Assets/Scenes/IPS_Game8.unity";
        var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenePath);
        
        // 1. Find Canvas
        GameObject canvasObj = GameObject.Find("Canvas");
        if (canvasObj == null)
        {
            Debug.LogError("Canvas not found!");
            return;
        }
        
        // Find SoalText and update instructions
        GameObject soalTextObj = GameObject.Find("Canvas/SoalText");
        if (soalTextObj != null)
        {
            TextMeshProUGUI tmpText = soalTextObj.GetComponentInChildren<TextMeshProUGUI>();
            if (tmpText != null)
            {
                tmpText.text = "Pasangkan gambar warisan budaya di bawah ke kategori yang sesuai!";
            }
        }
        
        // Delete any existing Soal or Soal (1)
        GameObject oldSoal = GameObject.Find("Canvas/Soal");
        if (oldSoal != null) Object.DestroyImmediate(oldSoal);
        GameObject oldSoal1 = GameObject.Find("Canvas/Soal (1)");
        if (oldSoal1 != null) Object.DestroyImmediate(oldSoal1);
        
        // Load Bordder sprite
        Sprite borderSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Assets/Bordder.png");
        Sprite buttonSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Assets/Button.png");
        
        Color teal = new Color(0.02f, 0.50f, 0.56f, 1f);
        Color gold = new Color(0.91f, 0.77f, 0.42f, 1f);
        
        List<DropZone> newDropZones = new List<DropZone>();
        
        // 2. Create Left Category: Soal (1) - Warisan Budaya Benda
        GameObject soal1Obj = new GameObject("Soal (1)");
        soal1Obj.layer = 5;
        soal1Obj.transform.SetParent(canvasObj.transform, false);
        
        RectTransform rt1 = soal1Obj.AddComponent<RectTransform>();
        rt1.anchorMin = new Vector2(0.5f, 1.0f);
        rt1.anchorMax = new Vector2(0.5f, 1.0f);
        rt1.anchoredPosition = new Vector2(-240f, -370f);
        rt1.sizeDelta = new Vector2(440f, 500f);
        
        soal1Obj.AddComponent<CanvasRenderer>();
        UnityEngine.UI.Image img1 = soal1Obj.AddComponent<UnityEngine.UI.Image>();
        img1.sprite = borderSprite;
        img1.color = teal;
        
        // Add Title Text
        GameObject t1Obj = new GameObject("Text (TMP)");
        t1Obj.layer = 5;
        t1Obj.transform.SetParent(soal1Obj.transform, false);
        RectTransform rtT1 = t1Obj.AddComponent<RectTransform>();
        rtT1.anchoredPosition = new Vector2(0f, 210f);
        rtT1.sizeDelta = new Vector2(400f, 50f);
        TextMeshProUGUI tmpT1 = t1Obj.AddComponent<TextMeshProUGUI>();
        tmpT1.text = "Warisan Budaya Benda";
        tmpT1.fontSize = 28;
        tmpT1.alignment = TextAlignmentOptions.Center;
        tmpT1.color = Color.white;
        
        // Add Description Text
        GameObject d1Obj = new GameObject("Text (TMP) (1)");
        d1Obj.layer = 5;
        d1Obj.transform.SetParent(soal1Obj.transform, false);
        RectTransform rtD1 = d1Obj.AddComponent<RectTransform>();
        rtD1.anchoredPosition = new Vector2(0f, 160f);
        rtD1.sizeDelta = new Vector2(400f, 50f);
        TextMeshProUGUI tmpD1 = d1Obj.AddComponent<TextMeshProUGUI>();
        tmpD1.text = "Warisan budaya yang bisa dilihat dan diraba.";
        tmpD1.fontSize = 18;
        tmpD1.alignment = TextAlignmentOptions.Center;
        tmpD1.color = Color.white;
        
        // Add Benda Drop Zone (Single large drop zone)
        GameObject dBendaObj = new GameObject("Drop_Benda");
        dBendaObj.layer = 5;
        dBendaObj.transform.SetParent(soal1Obj.transform, false);
        
        RectTransform rtBenda = dBendaObj.AddComponent<RectTransform>();
        rtBenda.anchoredPosition = new Vector2(0f, -60f);
        rtBenda.sizeDelta = new Vector2(400f, 340f);
        
        dBendaObj.AddComponent<CanvasRenderer>();
        UnityEngine.UI.Image imgBenda = dBendaObj.AddComponent<UnityEngine.UI.Image>();
        imgBenda.color = new Color(0f, 0f, 0f, 0f); // transparent
        imgBenda.raycastTarget = true;
        
        DropZone dzBenda = dBendaObj.AddComponent<DropZone>();
        dzBenda.capacity = 3;
        
        // Add Vertical Layout Group for automatic child positioning
        var layoutBenda = dBendaObj.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
        layoutBenda.childAlignment = TextAnchor.MiddleCenter;
        layoutBenda.spacing = 15f;
        layoutBenda.childControlWidth = false;
        layoutBenda.childControlHeight = false;
        layoutBenda.childForceExpandWidth = false;
        layoutBenda.childForceExpandHeight = false;
        
        newDropZones.Add(dzBenda);
        
        // 3. Create Right Category: Soal - Warisan Budaya Tak Benda
        GameObject soalObj = new GameObject("Soal");
        soalObj.layer = 5;
        soalObj.transform.SetParent(canvasObj.transform, false);
        
        RectTransform rt2 = soalObj.AddComponent<RectTransform>();
        rt2.anchorMin = new Vector2(0.5f, 1.0f);
        rt2.anchorMax = new Vector2(0.5f, 1.0f);
        rt2.anchoredPosition = new Vector2(240f, -370f);
        rt2.sizeDelta = new Vector2(440f, 500f);
        
        soalObj.AddComponent<CanvasRenderer>();
        UnityEngine.UI.Image img2 = soalObj.AddComponent<UnityEngine.UI.Image>();
        img2.sprite = borderSprite;
        img2.color = gold;
        
        // Add Title Text
        GameObject t2Obj = new GameObject("Text (TMP)");
        t2Obj.layer = 5;
        t2Obj.transform.SetParent(soalObj.transform, false);
        RectTransform rtT2 = t2Obj.AddComponent<RectTransform>();
        rtT2.anchoredPosition = new Vector2(0f, 210f);
        rtT2.sizeDelta = new Vector2(400f, 50f);
        TextMeshProUGUI tmpT2 = t2Obj.AddComponent<TextMeshProUGUI>();
        tmpT2.text = "Warisan Budaya Tak Benda";
        tmpT2.fontSize = 28;
        tmpT2.alignment = TextAlignmentOptions.Center;
        tmpT2.color = Color.white;
        
        // Add Description Text
        GameObject d2Obj = new GameObject("Text (TMP) (1)");
        d2Obj.layer = 5;
        d2Obj.transform.SetParent(soalObj.transform, false);
        RectTransform rtD2 = d2Obj.AddComponent<RectTransform>();
        rtD2.anchoredPosition = new Vector2(0f, 160f);
        rtD2.sizeDelta = new Vector2(400f, 50f);
        TextMeshProUGUI tmpD2 = d2Obj.AddComponent<TextMeshProUGUI>();
        tmpD2.text = "Warisan budaya yang tidak bisa diraba, namun bisa dilihat di sekitar kita.";
        tmpD2.fontSize = 18;
        tmpD2.alignment = TextAlignmentOptions.Center;
        tmpD2.color = Color.white;
        
        // Add Tak Benda Drop Zone (Single large drop zone)
        GameObject dTakBendaObj = new GameObject("Drop_TakBenda");
        dTakBendaObj.layer = 5;
        dTakBendaObj.transform.SetParent(soalObj.transform, false);
        
        RectTransform rtTakBenda = dTakBendaObj.AddComponent<RectTransform>();
        rtTakBenda.anchoredPosition = new Vector2(0f, -60f);
        rtTakBenda.sizeDelta = new Vector2(400f, 340f);
        
        dTakBendaObj.AddComponent<CanvasRenderer>();
        UnityEngine.UI.Image imgTakBenda = dTakBendaObj.AddComponent<UnityEngine.UI.Image>();
        imgTakBenda.color = new Color(0f, 0f, 0f, 0f); // transparent
        imgTakBenda.raycastTarget = true;
        
        DropZone dzTakBenda = dTakBendaObj.AddComponent<DropZone>();
        dzTakBenda.capacity = 3;
        
        // Add Vertical Layout Group for automatic child positioning
        var layoutTakBenda = dTakBendaObj.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
        layoutTakBenda.childAlignment = TextAnchor.MiddleCenter;
        layoutTakBenda.spacing = 15f;
        layoutTakBenda.childControlWidth = false;
        layoutTakBenda.childControlHeight = false;
        layoutTakBenda.childForceExpandWidth = false;
        layoutTakBenda.childForceExpandHeight = false;
        
        newDropZones.Add(dzTakBenda);
        
        // 4. Update DropZoneManager
        GameObject dzManagerObj = GameObject.Find("DropzoneManager");
        if (dzManagerObj != null)
        {
            DropZoneManager dzManager = dzManagerObj.GetComponent<DropZoneManager>();
            if (dzManager != null)
            {
                dzManager.dropZones = newDropZones.ToArray();
                EditorUtility.SetDirty(dzManager);
            }
        }
        
        // 5. Recreate Answer Buttons under Papan Tulis
        GameObject papanTulis = GameObject.Find("Canvas/Papan Tulis");
        if (papanTulis != null)
        {
            List<GameObject> oldButtons = new List<GameObject>();
            foreach (Transform child in papanTulis.transform)
            {
                if (child.name.StartsWith("AnswerBtn_"))
                {
                    oldButtons.Add(child.gameObject);
                }
            }
            foreach (var oldBtn in oldButtons)
            {
                Object.DestroyImmediate(oldBtn);
            }
            
            string[] btnNames = {
                "AnswerBtn_1", "AnswerBtn_2", "AnswerBtn_3",
                "AnswerBtn_4", "AnswerBtn_5", "AnswerBtn_6"
            };
            
            string[] spritePaths = {
                "Assets/Assets/Game/wb_pakaian.png",
                "Assets/Assets/Game/wb_bangunan.png",
                "Assets/Assets/Game/wb_senjata.png",
                "Assets/Assets/Game/wb_musik.png",
                "Assets/Assets/Game/wb_tarian.png",
                "Assets/Assets/Game/wb_adat.png"
            };
            
            Vector2[] btnPositions = {
                new Vector2(-300f, 100f), new Vector2(0f, 100f), new Vector2(300f, 100f),
                new Vector2(-300f, -50f), new Vector2(0f, -50f), new Vector2(300f, -50f)
            };
            
            System.Random rand = new System.Random();
            List<Vector2> shuffledPosList = new List<Vector2>(btnPositions);
            for (int k = shuffledPosList.Count - 1; k > 0; k--)
            {
                int swapIndex = rand.Next(k + 1);
                Vector2 temp = shuffledPosList[k];
                shuffledPosList[k] = shuffledPosList[swapIndex];
                shuffledPosList[swapIndex] = temp;
            }
            
            AudioClip snapSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/correct-356013.mp3");
            AudioClip failSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/wrong-answer-129254.mp3");
            
            for (int j = 0; j < btnNames.Length; j++)
            {
                GameObject bObj = new GameObject(btnNames[j]);
                bObj.layer = 5;
                bObj.transform.SetParent(papanTulis.transform, false);
                
                RectTransform rt = bObj.AddComponent<RectTransform>();
                rt.anchoredPosition = shuffledPosList[j];
                rt.sizeDelta = new Vector2(140f, 140f);
                
                bObj.AddComponent<CanvasRenderer>();
                UnityEngine.UI.Image img = bObj.AddComponent<UnityEngine.UI.Image>();
                Sprite spr = AssetDatabase.LoadAssetAtPath<Sprite>(spritePaths[j]);
                if (spr != null)
                {
                    img.sprite = spr;
                    img.overrideSprite = spr;
                }
                img.color = Color.white;
                img.raycastTarget = true;
                
                AudioSource audio = bObj.AddComponent<AudioSource>();
                audio.playOnAwake = true;
                audio.spatialBlend = 0f;
                audio.volume = 0.7f;
                
                BoxCollider2D col = bObj.AddComponent<BoxCollider2D>();
                col.size = new Vector2(140f, 140f);
                
                UIDraggable drag = bObj.AddComponent<UIDraggable>();
                drag.snapSound = snapSound;
                drag.failSound = failSound;
                
                if (j < 3)
                {
                    // Benda
                    var fieldAssigned = typeof(UIDraggable).GetField("assignedDropZone", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    fieldAssigned.SetValue(drag, newDropZones[0]);
                    
                    var fieldAlt = typeof(UIDraggable).GetField("alternativeDropZones", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    fieldAlt.SetValue(drag, new List<DropZone>());
                }
                else
                {
                    // Tak Benda
                    var fieldAssigned = typeof(UIDraggable).GetField("assignedDropZone", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    fieldAssigned.SetValue(drag, newDropZones[1]);
                    
                    var fieldAlt = typeof(UIDraggable).GetField("alternativeDropZones", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    fieldAlt.SetValue(drag, new List<DropZone>());
                }
                
                EditorUtility.SetDirty(drag);
            }
        }
        
        // 6. Ensure Sibling Index ordering is correct to avoid UI overlay overlapping!
        SetChildIndex(canvasObj.transform, "BG", 0);
        SetChildIndex(canvasObj.transform, "Soal (1)", 1);
        SetChildIndex(canvasObj.transform, "Soal", 2);
        SetChildIndex(canvasObj.transform, "SoalText", 3);
        SetChildIndex(canvasObj.transform, "Sound Button", 4);
        SetChildIndex(canvasObj.transform, "Restart Button", 5);
        SetChildIndex(canvasObj.transform, "SoundToggle", 6);
        SetChildIndex(canvasObj.transform, "BalikHome", 7);
        SetChildIndex(canvasObj.transform, "Papan Tulis", 8);
        SetChildIndex(canvasObj.transform, "PanelPopUp", 9);
        SetChildIndex(canvasObj.transform, "PanelPopUp Restart", 10);
        SetChildIndex(canvasObj.transform, "Panel Info Soal", 11);
        
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
        Debug.Log("IPS Game 8 Setup Refactored completed successfully!");
    }
    
    private static void SetChildIndex(Transform parent, string childName, int desiredIndex)
    {
        Transform child = parent.Find(childName);
        if (child != null)
        {
            int actualIndex = Mathf.Min(desiredIndex, parent.childCount - 1);
            child.SetSiblingIndex(actualIndex);
        }
    }
}
