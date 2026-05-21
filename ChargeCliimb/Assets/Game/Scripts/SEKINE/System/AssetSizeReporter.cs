/*
    Editorを前提にしたスクリプトのため現在は無効化
    Assetsフォルダのサイズ量が大きい順にレポートを出力するエディタ拡張ツール
 */

//using UnityEngine;
//using UnityEditor;
//using System.IO;
//using System.Linq;

//public class AssetSizeReporter : EditorWindow
//{
//    [MenuItem("Tools/Asset Size Reporter")]
//    public static void ShowWindow()
//    {
//        GetWindow<AssetSizeReporter>("Asset Size Reporter");
//    }

//    private void OnGUI()
//    {
//        if (GUILayout.Button("レポート生成"))
//        {
//            GenerateReport();
//        }
//    }

//    private void GenerateReport()
//    {
//        string[] allAssets = Directory.GetFiles(Application.dataPath, "*.*", SearchOption.AllDirectories)
//            .Where(s => !s.EndsWith(".meta")).ToArray();

//        var assetSizes = allAssets.Select(path => new
//        {
//            Path = "Assets" + path.Substring(Application.dataPath.Length).Replace("\\", "/"),
//            Size = new FileInfo(path).Length
//        })
//        .OrderByDescending(a => a.Size)
//        .ToList();

//        string report = "---- Asset Size Report ----\n";
//        foreach (var asset in assetSizes)
//        {
//            report += $"{asset.Path} : {asset.Size / 1024f:F2} KB\n";
//        }

//        string filePath = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop), "AssetSizeReport.txt");
//        File.WriteAllText(filePath, report);

//        EditorUtility.DisplayDialog("Asset Size Reporter", "レポートをデスクトップに出力しました:\n" + filePath, "OK");
//    }
//}