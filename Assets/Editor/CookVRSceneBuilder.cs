using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class CookVRSceneBuilder
{
    private static Transform table;

    [MenuItem("CookVR/1. Собрать демо-сцену")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        // Освещение
        var lightGo = new GameObject("Directional Light");
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightGo.transform.rotation = Quaternion.Euler(50, -30, 0);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.75f, 0.78f, 0.82f);

        // Создание объектов
        MakeFloor();
        MakeTableWithStove();

        Vector3 board = MakeBoardAndKnife();
        MakeEgg(board);
        MakePlate();

        // Игровые менеджеры
        new GameObject("RecipeManager").AddComponent<RecipeManager>();
        new GameObject("Bootstrap").AddComponent<GameBootstrap>();

        // Состояние игры
        CookVRState.StoveOn = false;
        CookVRState.Pan = Object.FindFirstObjectByType<CookingZone>();
        CookVRState.Plate = Object.FindFirstObjectByType<PlateZone>();

        // Сохранение сцены
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
        {
            AssetDatabase.CreateFolder("Assets", "Scenes");
        }

        EditorSceneManager.SaveScene(
            scene,
            "Assets/Scenes/CookVR_Demo.unity"
        );

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(
                "Assets/Scenes/CookVR_Demo.unity",
                true
            )
        };

        Debug.Log("[CookVR] Сцена успешно собрана!");
    }

    // Создание материала
    private static Material Mat(Color color)
    {
        var material = new Material(Shader.Find("Standard"));
        material.color = color;
        return material;
    }

    // Создание примитива
    private static GameObject Prim(
        PrimitiveType type,
        string name,
        Vector3 position,
        Vector3 scale,
        Color color,
        Transform parent = null)
    {
        var go = GameObject.CreatePrimitive(type);

        go.name = name;
        go.transform.position = position;
        go.transform.localScale = scale;

        var renderer = go.GetComponent<Renderer>();

        if (renderer != null)
        {
            renderer.sharedMaterial = Mat(color);
        }

        if (parent != null)
        {
            go.transform.SetParent(parent, true);
        }

        return go;
    }

    // Универсальное добавление Rigidbody
    private static Rigidbody EnsureRigidbody(GameObject go)
    {
        Rigidbody rb = go.GetComponent<Rigidbody>();

        if (rb == null)
        {
            rb = go.AddComponent<Rigidbody>();
        }

        if (rb == null)
        {
            throw new System.Exception(
                "Не удалось добавить Rigidbody объекту: " + go.name
            );
        }

        return rb;
    }

    // Пол
    private static void MakeFloor()
    {
        Prim(
            PrimitiveType.Plane,
            "Floor",
            Vector3.zero,
            Vector3.one * 4,
            new Color(0.55f, 0.5f, 0.45f)
        );
    }

    // Стол, плита, сковорода
    private static void MakeTableWithStove()
    {
        table = Prim(
            PrimitiveType.Cube,
            "Стол",
            new Vector3(0, 0.5f, 1.2f),
            new Vector3(2.4f, 1f, 1f),
            new Color(0.6f, 0.45f, 0.3f)
        ).transform;

        // Плита
        Prim(
            PrimitiveType.Cube,
            "Плита",
            new Vector3(-0.6f, 1.06f, 1.2f),
            new Vector3(0.7f, 0.12f, 0.6f),
            Color.black,
            table
        );

        // Конфорка
        Prim(
            PrimitiveType.Cylinder,
            "Конфорка",
            new Vector3(-0.6f, 1.14f, 1.2f),
            new Vector3(0.35f, 0.02f, 0.35f),
            new Color(0.2f, 0.2f, 0.2f),
            table
        );

        // Индикатор нагрева
        var indicatorObject = new GameObject("Indicator");
        indicatorObject.transform.position =
            new Vector3(-0.6f, 1.35f, 1.2f);

        var indicator = indicatorObject.AddComponent<Light>();
        indicator.type = LightType.Point;
        indicator.color = Color.red;
        indicator.range = 1.5f;
        indicator.intensity = 2f;
        indicator.enabled = false;

        // Ручка плиты
        var knob = Prim(
            PrimitiveType.Cylinder,
            "Ручка плиты",
            new Vector3(-0.25f, 1.15f, 1.5f),
            Vector3.one * 0.08f,
            Color.red,
            table
        );

        var knobBody = EnsureRigidbody(knob);
        knobBody.useGravity = false;
        knobBody.isKinematic = true;

        var knobComponent = knob.AddComponent<StoveKnob>();
        knobComponent.indicator = indicator;

        // Сковорода
        var pan = Prim(
            PrimitiveType.Cylinder,
            "Сковорода",
            new Vector3(-0.6f, 1.2f, 1.2f),
            new Vector3(0.4f, 0.06f, 0.4f),
            new Color(0.15f, 0.15f, 0.17f),
            table
        );

        var panBody = EnsureRigidbody(pan);
        panBody.useGravity = false;
        panBody.isKinematic = true;

        var panZone = pan.AddComponent<CookingZone>();
        panZone.cookTime = 12f;

        var panTrigger = pan.AddComponent<SphereCollider>();
        panTrigger.isTrigger = true;
        panTrigger.radius = 0.5f;
        panTrigger.center = new Vector3(0, 0.6f, 0);
    }

    // Разделочная доска и нож
    private static Vector3 MakeBoardAndKnife()
    {
        var board = Prim(
            PrimitiveType.Cube,
            "Разделочная доска",
            new Vector3(0.5f, 1.06f, 1.2f),
            new Vector3(0.6f, 0.04f, 0.4f),
            new Color(0.85f, 0.75f, 0.55f),
            table
        );

        var knife = Prim(
            PrimitiveType.Cube,
            "Нож",
            new Vector3(0.5f, 1.15f, 1.0f),
            new Vector3(0.05f, 0.02f, 0.3f),
            Color.gray,
            table
        );

        var knifeBody = EnsureRigidbody(knife);
        knifeBody.useGravity = false;
        knifeBody.isKinematic = true;

        knife.AddComponent<Knife>();

        return board.transform.position;
    }

    // Яйцо
    private static void MakeEgg(Vector3 near)
    {
        var egg = Prim(
            PrimitiveType.Sphere,
            "Яйцо",
            near + new Vector3(0, 0.15f, -0.25f),
            Vector3.one * 0.12f,
            new Color(0.95f, 0.9f, 0.75f),
            table
        );

        var eggBody = EnsureRigidbody(egg);
        eggBody.useGravity = true;
        eggBody.isKinematic = false;

        var ingredient = egg.AddComponent<Ingredient>();
        ingredient.ingredientName = "Яйцо";
    }

    // Тарелка
    private static void MakePlate()
    {
        var plate = Prim(
            PrimitiveType.Cylinder,
            "Тарелка",
            new Vector3(0, 1.06f, 0.6f),
            new Vector3(0.35f, 0.02f, 0.35f),
            Color.white,
            table
        );

        var plateBody = EnsureRigidbody(plate);
        plateBody.useGravity = false;
        plateBody.isKinematic = true;

        plate.AddComponent<PlateZone>();

        var trigger = plate.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 0.5f;
        trigger.center = new Vector3(0, 2f, 0);
    }
}