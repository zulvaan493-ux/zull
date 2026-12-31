using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class SceneBuilder
{
    [MenuItem("Tools/Coin Runner/Build Scene")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        Directory.CreateDirectory("Assets/Materials");
        Directory.CreateDirectory("Assets/Scenes");
        AssetDatabase.Refresh();

        Material orange = Mat("Orange", new Color(1f, 0.5f, 0f));
        Material light = Mat("LightGreen", new Color(0.55f, 0.85f, 0.4f));
        Material green = Mat("Green", new Color(0.25f, 0.65f, 0.25f));
        Material yellow = Mat("Yellow", new Color(1f, 0.85f, 0f));
        Material red = Mat("Red", new Color(0.8f, 0.15f, 0.1f));

        // Lintasan
        GameObject road = new GameObject("Road");
        BoxCollider floor = road.AddComponent<BoxCollider>();
        floor.center = new Vector3(0, -0.5f, 50);
        floor.size = new Vector3(8, 1, 140);
        for (int i = 0; i < 28; i++)
            Part(PrimitiveType.Cube, road.transform, new Vector3(0, -0.5f, -17.5f + i * 5), new Vector3(8, 1, 5), i % 2 == 0 ? light : green);

        // Karakter
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0, 0.05f, 0);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.center = new Vector3(0, 1, 0);
        cc.height = 2;
        cc.radius = 0.35f;
        Part(PrimitiveType.Cube, player.transform, new Vector3(0, 1.15f, 0), new Vector3(0.6f, 0.7f, 0.35f), orange);
        Part(PrimitiveType.Sphere, player.transform, new Vector3(0, 1.75f, 0), Vector3.one * 0.45f, orange);
        PlayerMovement movement = player.AddComponent<PlayerMovement>();
        movement.limbs = new[] {
            Limb(player.transform, "LeftArm", new Vector3(-0.4f, 1.45f, 0), orange),
            Limb(player.transform, "RightArm", new Vector3(0.4f, 1.45f, 0), orange),
            Limb(player.transform, "LeftLeg", new Vector3(-0.17f, 0.8f, 0), orange),
            Limb(player.transform, "RightLeg", new Vector3(0.17f, 0.8f, 0), orange) };
        player.AddComponent<CoinCollector>();

        // Template koin
        GameObject coin = new GameObject("CoinTemplate");
        SphereCollider sc = coin.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 0.45f;
        coin.AddComponent<Rigidbody>().isKinematic = true;
        coin.AddComponent<CoinRotation>();
        Part(PrimitiveType.Cylinder, coin.transform, Vector3.zero, new Vector3(0.8f, 0.07f, 0.8f), yellow)
            .transform.localRotation = Quaternion.Euler(90, 0, 0);
        coin.SetActive(false);

        // Template rintangan
        GameObject obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obstacle.name = "ObstacleTemplate";
        obstacle.transform.localScale = new Vector3(1.8f, 1.2f, 0.8f);
        obstacle.GetComponent<Renderer>().sharedMaterial = red;
        obstacle.GetComponent<BoxCollider>().isTrigger = true;
        obstacle.AddComponent<Rigidbody>().isKinematic = true;
        obstacle.AddComponent<ObstacleController>();
        obstacle.SetActive(false);

        // Kamera Third Person dan langit biru
        Camera cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.45f, 0.75f, 1f);
        cam.transform.position = new Vector3(0, 4, -6);
        cam.transform.rotation = Quaternion.Euler(20, 0, 0);
        cam.gameObject.AddComponent<CameraFollow>().target = player.transform;

        // Sistem game
        GameObject systems = new GameObject("GameSystems");
        GameManager gm = systems.AddComponent<GameManager>();
        gm.ui = systems.AddComponent<UIManager>();
        LevelSpawner spawner = systems.AddComponent<LevelSpawner>();
        spawner.player = player.transform;
        spawner.road = road.transform;
        spawner.coinTemplate = coin;
        spawner.obstacleTemplate = obstacle;

        const string path = "Assets/Scenes/CoinRunner.unity";
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
        Debug.Log("Scene Coin Runner siap. Tekan Play.");
    }

    static Material Mat(string name, Color color)
    {
        RenderPipelineAsset rp = GraphicsSettings.currentRenderPipeline;
        Material m = new Material(rp != null ? rp.defaultShader : Shader.Find("Standard"));
        m.color = color;
        AssetDatabase.CreateAsset(m, "Assets/Materials/" + name + ".mat");
        return m;
    }

    static GameObject Part(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        return g;
    }

    static Transform Limb(Transform parent, string name, Vector3 pos, Material mat)
    {
        Transform pivot = new GameObject(name).transform;
        pivot.SetParent(parent, false);
        pivot.localPosition = pos;
        Part(PrimitiveType.Cube, pivot, new Vector3(0, -0.38f, 0), new Vector3(0.18f, 0.75f, 0.2f), mat);
        return pivot;
    }
}
