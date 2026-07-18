using TocaLife.Content;
using TocaLife.Save;
using TocaLife.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TocaLife.Core
{
    /// <summary>
    /// エントリポイント。空のシーンで Play するだけで、カメラ/入力/UI/ワールドを自動構築する。
    /// （シーンを手で組まなくても動くようにするための仕組み。本番はシーン/プレハブ化推奨。）
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        GameManager _game;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoStart()
        {
            var go = new GameObject("[TocaLife]");
            DontDestroyOnLoad(go);
            go.AddComponent<GameBootstrap>().Boot();
        }

        void Boot()
        {
            Application.targetFrameRate = 60;

            var cam = EnsureCamera();
            EnsureEventSystem();

            var input = gameObject.AddComponent<TouchInputManager>();
            input.Cam = cam;

            _game = gameObject.AddComponent<GameManager>();
            var catalog = DefaultCatalog.Build();
            _game.Setup(catalog, input);

            // セーブがあれば復元、なければ既定シーン
            var saved = SaveSystem.Load();
            if (!_game.RestoreState(saved))
                _game.BuildDefaultScene();

            var hud = gameObject.AddComponent<HudController>();
            hud.Build(_game, cam);

            // 定期オートセーブ
            InvokeRepeating(nameof(Autosave), 3f, 3f);
        }

        void Autosave() => _game.AutosaveIfDirty();

        Camera EnsureCamera()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.transform.position = new Vector3(0, 0, -10);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.1f, 0.1f, 0.12f);
            return cam;
        }

        void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null) return;
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }
}
