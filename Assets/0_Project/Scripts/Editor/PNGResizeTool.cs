using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class PNGResizeTool : EditorWindow
{
    private class PNGFileEntry
    {
        public string assetPath;
        public int origWidth;
        public int origHeight;
        public int newWidth;
        public int newHeight;
        public bool NeedsResize => origWidth != newWidth || origHeight != newHeight;
    }

    private List<PNGFileEntry> _files = new List<PNGFileEntry>();
    private Vector2 _scrollPos;

    [MenuItem("Tools/PNG Resize to Div4")]
    static void Open()
    {
        GetWindow<PNGResizeTool>("PNG Resize to Div4").minSize = new Vector2(540, 300);
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(4);

        if (GUILayout.Button("Scan Selection", GUILayout.Height(28)))
            ScanSelection();

        EditorGUILayout.Space(4);

        if (_files.Count == 0)
        {
            EditorGUILayout.HelpBox("Chọn file PNG hoặc folder trong Project window rồi nhấn Scan Selection.", MessageType.Info);
            return;
        }

        DrawTable();

        EditorGUILayout.Space(6);

        int resizeCount = 0;
        foreach (var f in _files)
            if (f.NeedsResize) resizeCount++;

        EditorGUILayout.LabelField($"Tổng: {_files.Count} file  |  Cần resize: {resizeCount} file  |  Đã đúng: {_files.Count - resizeCount} file");

        EditorGUILayout.Space(4);

        GUI.enabled = resizeCount > 0;
        if (GUILayout.Button($"Resize {resizeCount} file", GUILayout.Height(30)))
            ProcessFiles();
        GUI.enabled = true;
    }

    private void DrawTable()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        EditorGUILayout.LabelField("Tên file", EditorStyles.boldLabel, GUILayout.Width(220));
        EditorGUILayout.LabelField("Kích thước gốc", EditorStyles.boldLabel, GUILayout.Width(120));
        EditorGUILayout.LabelField("Kích thước mới", EditorStyles.boldLabel, GUILayout.Width(120));
        EditorGUILayout.LabelField("Trạng thái", EditorStyles.boldLabel, GUILayout.Width(80));
        EditorGUILayout.EndHorizontal();

        _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);

        foreach (var f in _files)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(Path.GetFileName(f.assetPath), GUILayout.Width(220));
            EditorGUILayout.LabelField($"{f.origWidth} x {f.origHeight}", GUILayout.Width(120));
            EditorGUILayout.LabelField($"{f.newWidth} x {f.newHeight}", GUILayout.Width(120));

            var statusStyle = new GUIStyle(EditorStyles.label);
            statusStyle.normal.textColor = f.NeedsResize ? new Color(1f, 0.7f, 0f) : new Color(0.2f, 0.8f, 0.2f);
            EditorGUILayout.LabelField(f.NeedsResize ? "Cần resize" : "OK", statusStyle, GUILayout.Width(80));

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();
    }

    private void ScanSelection()
    {
        _files.Clear();

        var assetPaths = new List<string>();
        foreach (var guid in Selection.assetGUIDs)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (AssetDatabase.IsValidFolder(path))
                CollectPNGsInFolder(path, assetPaths);
            else if (path.ToLowerInvariant().EndsWith(".png"))
                assetPaths.Add(path);
        }

        foreach (var assetPath in assetPaths)
        {
            string fullPath = Application.dataPath + assetPath.Substring("Assets".Length);
            var bytes = File.ReadAllBytes(fullPath);
            var tex = new Texture2D(2, 2);
            if (!tex.LoadImage(bytes))
            {
                DestroyImmediate(tex);
                continue;
            }

            int ow = tex.width, oh = tex.height;
            DestroyImmediate(tex);

            _files.Add(new PNGFileEntry
            {
                assetPath = assetPath,
                origWidth = ow,
                origHeight = oh,
                newWidth = RoundToDiv4(ow),
                newHeight = RoundToDiv4(oh),
            });
        }

        Repaint();
    }

    private void CollectPNGsInFolder(string folder, List<string> result)
    {
        var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
        foreach (var guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.ToLowerInvariant().EndsWith(".png"))
                result.Add(path);
        }
    }

    private static int RoundToDiv4(int value)
    {
        int remainder = value % 4;
        if (remainder == 0) return value;
        return remainder <= 2 ? value - remainder : value + (4 - remainder);
    }

    private void ProcessFiles()
    {
        int count = 0;
        try
        {
            AssetDatabase.StartAssetEditing();

            foreach (var f in _files)
            {
                if (!f.NeedsResize) continue;

                string fullPath = Application.dataPath + f.assetPath.Substring("Assets".Length);
                var bytes = File.ReadAllBytes(fullPath);

                var srcTex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                srcTex.LoadImage(bytes);

                var rt = RenderTexture.GetTemporary(f.newWidth, f.newHeight, 0, RenderTextureFormat.ARGB32);
                var prevRT = RenderTexture.active;

                Graphics.Blit(srcTex, rt);
                RenderTexture.active = rt;

                var dstTex = new Texture2D(f.newWidth, f.newHeight, TextureFormat.RGBA32, false);
                dstTex.ReadPixels(new Rect(0, 0, f.newWidth, f.newHeight), 0, 0);
                dstTex.Apply();

                RenderTexture.active = prevRT;
                RenderTexture.ReleaseTemporary(rt);
                DestroyImmediate(srcTex);

                File.WriteAllBytes(fullPath, dstTex.EncodeToPNG());
                DestroyImmediate(dstTex);

                count++;
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
            AssetDatabase.Refresh();
        }

        EditorUtility.DisplayDialog("Hoàn thành", $"Đã resize {count} file PNG thành công.", "OK");
        ScanSelection();
    }
}
