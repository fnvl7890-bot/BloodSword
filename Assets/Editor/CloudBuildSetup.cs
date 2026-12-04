using UnityEditor;
using UnityEngine;
using System.IO;

public static class CloudBuildSetup
{
    public static void PreExport()
    {
        Setup.Generate();
        var graphics = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]);
        var shaders = graphics.FindProperty("m_AlwaysIncludedShaders");
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit != null && shaders != null) {
            shaders.InsertArrayElementAtIndex(shaders.arraySize);
            shaders.GetArrayElementAtIndex(shaders.arraySize - 1).objectReferenceValue = lit;
            graphics.ApplyModifiedProperties();
        }
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        EditorUserBuildSettings.buildAppBundle = false;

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
