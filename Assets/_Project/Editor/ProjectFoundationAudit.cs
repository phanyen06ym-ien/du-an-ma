using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DuAnMa.Editor
{
    public static class ProjectFoundationAudit
    {
        [MenuItem("Tools/Project Foundation/Check Folders")]
        public static void CheckFolders()
        {
            string[] folders =
            {
                "Assets/_Project/Animations/Characters",
                "Assets/_Project/Animations/Controllers",
                "Assets/_Project/Audio/Music",
                "Assets/_Project/Audio/SFX",
                "Assets/_Project/Audio/Ambience",
                "Assets/_Project/Models/Characters",
                "Assets/_Project/Models/Environment",
                "Assets/_Project/Models/Props",
                "Assets/_Project/Materials/Characters",
                "Assets/_Project/Materials/Environment",
                "Assets/_Project/Materials/Props",
                "Assets/_Project/Materials/Physics",
                "Assets/_Project/Textures/Characters",
                "Assets/_Project/Textures/Environment",
                "Assets/_Project/Textures/Props",
                "Assets/_Project/Textures/UI",
                "Assets/_Project/Prefabs/Characters",
                "Assets/_Project/Prefabs/Environment",
                "Assets/_Project/Prefabs/Props",
                "Assets/_Project/Prefabs/UI",
                "Assets/_Project/Scenes/Development",
                "Assets/_Project/Scenes/Gameplay",
                "Assets/_Project/Scenes/UI",
                "Assets/_Project/Scripts/Core",
                "Assets/_Project/Scripts/Camera",
                "Assets/_Project/Scripts/Input",
                "Assets/_Project/Scripts/Physics",
                "Assets/_Project/Scripts/Combat",
                "Assets/_Project/Scripts/Gameplay",
                "Assets/_Project/Scripts/Match",
                "Assets/_Project/Scripts/Networking",
                "Assets/_Project/Scripts/Audio",
                "Assets/_Project/UI/Fonts",
                "Assets/_Project/UI/Icons",
                "Assets/_Project/UI/Screens",
                "Assets/_Project/Settings/Match",
                "Assets/_Project/Editor",
                "Assets/_Project/Tests/EditMode",
                "Assets/_Project/Tests/PlayMode",
                "Assets/_Project/VFX",
            };
            var missing = new List<string>();
            foreach (string folder in folders)
                if (!AssetDatabase.IsValidFolder(folder)) missing.Add(folder);

            if (missing.Count == 0)
            {
                Debug.Log($"[Project Foundation] {folders.Length}/{folders.Length} required asset folders found. Import settings and Play Mode still require testing.");
                EditorUtility.DisplayDialog("Project Foundation", $"All {folders.Length} asset folders are present.", "OK");
            }
            else
            {
                Debug.LogWarning("[Project Foundation] Missing folders:\n" + string.Join("\n", missing));
                EditorUtility.DisplayDialog("Project Foundation", $"{missing.Count} missing folder(s). See Console.", "OK");
            }
        }
    }
}
