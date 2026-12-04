using UnityEditor;
using UnityEngine;
using System.IO;

public static class CloudBuildSetup
{
    public static void PreExport()
    {
        Setup.Generate();

        if (!File.Exists("Assets/Battle.unity"))
            throw new System.Exception("Battle scene missing");

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(
                "Assets/Battle.unity", true)
        };

        AssetDatabase.SaveAssets();
        Debug.Log("BloodSword scene ready");
    }
}
