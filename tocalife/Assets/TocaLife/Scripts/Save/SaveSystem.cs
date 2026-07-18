using System.IO;
using UnityEngine;

namespace TocaLife.Save
{
    /// <summary>
    /// シーン状態を JSON でローカル保存/読込する。
    /// 保存先: Application.persistentDataPath（端末ごとの永続領域）。
    /// </summary>
    public static class SaveSystem
    {
        static string FilePath => Path.Combine(Application.persistentDataPath, "tocalife_scene.json");

        public static bool HasSave => File.Exists(FilePath);

        public static void Save(SceneStateData data)
        {
            try
            {
                var json = JsonUtility.ToJson(data, prettyPrint: true);
                File.WriteAllText(FilePath, json);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[TocaLife] Save failed: {e.Message}");
            }
        }

        public static SceneStateData Load()
        {
            try
            {
                if (!HasSave) return null;
                var json = File.ReadAllText(FilePath);
                return JsonUtility.FromJson<SceneStateData>(json);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[TocaLife] Load failed: {e.Message}");
                return null;
            }
        }

        public static void Delete()
        {
            if (File.Exists(FilePath)) File.Delete(FilePath);
        }
    }
}
