#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PrototypeSceneBuilder
{
    [MenuItem("FPS Zumbi/Criar cena de protótipo jogável")]
    public static void CreatePrototypeScene()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Editor")) AssetDatabase.CreateFolder("Assets", "Editor");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0, .05f, 0);
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = .38f;
        GameObject cameraObject = new GameObject("Player Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition = new Vector3(0, 1.55f, 0);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 80;
        cameraObject.AddComponent<AudioListener>();
        player.AddComponent<PrototypeGame>();

        CreateBlock("Arena Floor", new Vector3(0, -.5f, 0), new Vector3(42, 1, 42), new Color(.18f, .24f, .27f));
        for (int i = 0; i < 16; i++)
        {
            float angle = i * Mathf.PI / 8;
            GameObject cover = CreateBlock("Arena Cover " + (i + 1), new Vector3(Mathf.Sin(angle) * 8, .65f, Mathf.Cos(angle) * 8), new Vector3(2.4f, 1.3f, 1.2f), new Color(.18f, .5f, .57f));
            cover.transform.rotation = Quaternion.Euler(0, i * 22.5f, 0);
        }
        GameObject lightObject = new GameObject("Arena Light");
        lightObject.transform.rotation = Quaternion.Euler(50, -30, 0);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.3f;
        RenderSettings.ambientLight = new Color(.5f, .52f, .56f);

        Selection.activeGameObject = player;
        const string path = "Assets/Scenes/PrototypeScene.unity";
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettingsScene[] current = EditorBuildSettings.scenes;
        bool exists = false;
        foreach (EditorBuildSettingsScene item in current) if (item.path == path) exists = true;
        if (!exists)
        {
            var updated = new EditorBuildSettingsScene[current.Length + 1];
            current.CopyTo(updated, 0);
            updated[current.Length] = new EditorBuildSettingsScene(path, true);
            EditorBuildSettings.scenes = updated;
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Cena criada em Assets/Scenes/PrototypeScene.unity. Pressione Play para iniciar.");
    }

    private static GameObject CreateBlock(string objectName, Vector3 position, Vector3 scale, Color color)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = objectName;
        block.transform.position = position;
        block.transform.localScale = scale;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        block.GetComponent<Renderer>().sharedMaterial = new Material(shader) { color = color };
        return block;
    }
}
#endif
