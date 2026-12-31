using System;
using System.IO;
using UnityEditor;
using UnityEngine;

internal static class EquipmentAssetCreator
{
    private const string CreateEquipmentMenuItem = "CONTEXT/MonoImporter/Create Equipment Asset";

    [MenuItem(CreateEquipmentMenuItem)]
    private static void CreateEquipmentAsset(MenuCommand command)
    {
        var importer = command.context as MonoImporter;
        var equipmentType = GetEquipmentType(importer);
        if (equipmentType == null)
        {
            Debug.LogError("The selected script is not a concrete Equipment subclass.");
            return;
        }

        var scriptDirectory = Path.GetDirectoryName(importer.assetPath);
        var parentDirectory = Path.GetDirectoryName(scriptDirectory)?.Replace('\\', '/');
        var path = EditorUtility.SaveFilePanelInProject(
            "Create Equipment Asset",
            equipmentType.Name,
            "asset",
            "Choose where to save the equipment asset.",
            string.IsNullOrEmpty(parentDirectory) ? "Assets" : parentDirectory);

        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        var equipment = (Equipment)ScriptableObject.CreateInstance(equipmentType);
        equipment.equipmentName = Path.GetFileNameWithoutExtension(path);
        AssetDatabase.CreateAsset(equipment, path);
        AssetDatabase.SaveAssets();
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = equipment;
    }

    [MenuItem(CreateEquipmentMenuItem, true)]
    private static bool CanCreateEquipmentAsset(MenuCommand command)
    {
        return GetEquipmentType(command.context as MonoImporter) != null;
    }

    private static Type GetEquipmentType(MonoImporter importer)
    {
        if (importer == null) return null;

        var script = importer.GetScript();
        var type = script != null ? script.GetClass() : null;
        if (type == null || type.IsAbstract || type.ContainsGenericParameters
            || !typeof(Equipment).IsAssignableFrom(type))
        {
            return null;
        }

        return type;
    }
}
