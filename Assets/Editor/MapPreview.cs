#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Chụp ảnh scene hiện tại ra file PNG để kiểm tra bố cục.</summary>
public static class MapPreview
{
    [MenuItem("Tools/BepTruong/Capture Game Screenshot")]
    public static void CaptureGame()
    {
        if (!EditorApplication.isPlaying)
        {
            Debug.LogWarning("[MapPreview] Chỉ chụp được khi đang Play.");
            return;
        }

        Directory.CreateDirectory("Captures");
        var file = "Captures/play_" + System.DateTime.Now.ToString("HHmmss") + ".png";
        ScreenCapture.CaptureScreenshot(file);
        Debug.Log("[MapPreview] Chụp game: " + Path.GetFullPath(file));
    }

    [MenuItem("Tools/BepTruong/Capture Map Preview")]
    public static void Capture()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("[MapPreview] Đang ở Play mode — dùng nút chụp trong game thay thế.");
            return;
        }

        var cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("[MapPreview] Không tìm thấy Main Camera");
            return;
        }

        Directory.CreateDirectory("Captures");

        int w = 1920, h = 1080;
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
        rt.filterMode = FilterMode.Point;
        var prevTarget = cam.targetTexture;
        cam.targetTexture = rt;
        cam.Render();

        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();

        var file = "Captures/scene_" + System.DateTime.Now.ToString("HHmmss") + ".png";
        File.WriteAllBytes(file, tex.EncodeToPNG());

        cam.targetTexture = prevTarget;
        RenderTexture.active = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);

        Debug.Log("[MapPreview] Đã lưu " + Path.GetFullPath(file));

        var png = AssetDatabase.LoadAssetAtPath<Texture2D>(file);
        AssetDatabase.Refresh();
        EditorUtility.RevealInFinder(Path.GetFullPath(file));
    }
}
#endif
