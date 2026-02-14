using UnityEngine;
using UnityEngine.EventSystems;

namespace PopRush
{
    public static class PopRushAutoEntry
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureGameRoot()
        {
            if (Object.FindObjectOfType<PopRushBootstrap>() != null)
            {
                return;
            }

            GameObject root = new GameObject("GameRoot");
            root.AddComponent<PopRushBootstrap>();
        }
    }

    public sealed class PopRushBootstrap : MonoBehaviour
    {
        [SerializeField] private Vector2Int boardSize = new Vector2Int(8, 10);

        private void Awake()
        {
            EnsureCamera();
            EnsureEventSystem();

            PopRushGame game = GetComponent<PopRushGame>();
            if (game == null)
            {
                game = gameObject.AddComponent<PopRushGame>();
            }

            game.Configure(boardSize.x, boardSize.y);
        }

        private static void EnsureCamera()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
            }

            camera.orthographic = true;
            camera.orthographicSize = 8.5f;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.07f, 0.08f, 0.11f);

            Skybox skybox = camera.GetComponent<Skybox>();
            if (skybox != null)
            {
                skybox.enabled = false;
            }

            Light sceneLight = Object.FindObjectOfType<Light>();
            if (sceneLight != null)
            {
                sceneLight.enabled = false;
            }
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            new GameObject(
                "EventSystem",
                typeof(EventSystem),
                typeof(StandaloneInputModule));
        }
    }
}
