using UnityEditor;
using System.IO;

[InitializeOnLoad]
public static class CloudBuildSetup
{
    static CloudBuildSetup()
    {
        EditorApplication.delayCall += Prepare;
    }

    public static void Prepare()
    {
        if (!File.Exists("Assets/Battle.unity"))
        {
            Setup.Generate();
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(
                "Assets/Battle.unity", true)
        };

        AssetDatabase.SaveAssets();
    }
}
