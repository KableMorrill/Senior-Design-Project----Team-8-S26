#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class StateTemplateCreator
{
    private const string ParentTemplatePath = "Assets/ScriptTemplates/PlayerParentState.cs.txt";
    private const string ChildTemplatePath  = "Assets/ScriptTemplates/PlayerChildState.cs.txt";

    [MenuItem("Assets/Create/Player States/Player Parent State", priority = 80)]
    public static void CreateParentState()
    {
        CreateFromTemplate(ParentTemplatePath, "NewPlayerParentState.cs");
    }

    [MenuItem("Assets/Create/Player States/Player Child State", priority = 81)]
    public static void CreateChildState()
    {
        CreateFromTemplate(ChildTemplatePath, "NewPlayerChildState.cs");
    }

    private static void CreateFromTemplate(string templatePath, string defaultName)
    {
        if (AssetDatabase.LoadAssetAtPath<TextAsset>(templatePath) == null)
        {
            Debug.LogError($"Template not found at: {templatePath}");
            return;
        }

        ProjectWindowUtil.CreateScriptAssetFromTemplateFile(templatePath, defaultName);
    }
}
#endif