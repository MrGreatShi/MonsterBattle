using System;
using System.IO;
using UnityEditor;
using UnityEngine;

internal static class BuffAssetCreator
{
    private const string CreateBuffMenuItem = "CONTEXT/MonoImporter/Create Buff Asset";

    [MenuItem(CreateBuffMenuItem)]
    private static void CreateBuffAsset(MenuCommand command)
    {
        var importer = command.context as MonoImporter;
        var buffType = GetBuffType(importer);
        if (buffType == null)
        {
            Debug.LogError("The selected script is not a concrete BuffBase subclass.");
            return;
        }

        var assetDirectory = Path.GetDirectoryName(importer.assetPath);
        if (string.IsNullOrEmpty(assetDirectory))
        {
            Debug.LogError("Could not determine the selected Buff script's folder.");
            return;
        }

        var path = EditorUtility.SaveFilePanelInProject(
            "Create Buff Asset",
            buffType.Name,
            "asset",
            "Choose where to save the Buff asset.",
            assetDirectory);

        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        var buff = ScriptableObject.CreateInstance(buffType);
        AssetDatabase.CreateAsset(buff, path);
        AssetDatabase.SaveAssets();
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = buff;
    }

    [MenuItem(CreateBuffMenuItem, true)]
    private static bool CanCreateBuffAsset(MenuCommand command)
    {
        return GetBuffType(command.context as MonoImporter) != null;
    }

    private static Type GetBuffType(MonoImporter importer)
    {
        if (importer == null)
        {
            return null;
        }

        var script = importer.GetScript();
        if (script == null)
        {
            return null;
        }

        var buffType = script.GetClass();
        if (buffType == null
            || buffType.IsAbstract
            || buffType.ContainsGenericParameters
            || !typeof(BuffBase).IsAssignableFrom(buffType))
        {
            return null;
        }

        return buffType;
    }
}
