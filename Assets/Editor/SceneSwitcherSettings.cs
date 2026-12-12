using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[FilePath("ProjectSettings/SceneSwitcher.asset", FilePathAttribute.Location.ProjectFolder)]
internal sealed class SceneSwitcherSettings : ScriptableSingleton<SceneSwitcherSettings>
{
    [SerializeField] private List<string> sceneGuids = new();

    internal List<string> SceneGuids => sceneGuids;

    internal void SaveList()
    {
        Save(true);
    }
}
