using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Herramienta de apoyo: arma las escenas del juego a partir de Assets/123.unity.
// Menu de Unity: BreakBlock > Configurar proyecto (Actividad Final)
public static class BreakBlockSetup
{
    const string Folder = "Assets/Scenes/";

    [MenuItem("BreakBlock/Configurar proyecto (Actividad Final)")]
    public static void Configurar()
    {
        if (!System.IO.File.Exists("Assets/123.unity"))
        {
            EditorUtility.DisplayDialog("BreakBlock", "No se encontro Assets/123.unity", "OK");
            return;
        }
        if (!EditorUtility.DisplayDialog("BreakBlock",
            "Se crearan (o sobrescribiran) MainMenu, Level1, Level2, Level3 y GameOver en Assets/Scenes.\n" +
            "La escena 123 original no se modifica.", "Continuar", "Cancelar"))
            return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        CrearNivel1();
        CrearNivelGrid("Level2", "2", "Level3", 7f, 4, 9, 1.6f, 0.7f, 3.6f);
        CrearNivelGrid("Level3", "3", "MainMenu", 8.5f, 6, 13, 1.25f, 0.6f, 3.8f);
        CrearMenuPrincipal();
        CrearGameOver();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(Folder + "MainMenu.unity", true),
            new EditorBuildSettingsScene(Folder + "Level1.unity", true),
            new EditorBuildSettingsScene(Folder + "Level2.unity", true),
            new EditorBuildSettingsScene(Folder + "Level3.unity", true),
            new EditorBuildSettingsScene(Folder + "GameOver.unity", true),
        };

        EditorSceneManager.OpenScene(Folder + "MainMenu.unity");
        EditorUtility.DisplayDialog("BreakBlock", "Listo. Abre MainMenu y presiona Play.", "OK");
    }

    // ---------- Niveles ----------

    static void CrearNivel1()
    {
        var scene = EditorSceneManager.OpenScene("Assets/123.unity", OpenSceneMode.Single);

        var blocks = new GameObject("Blocks");
        var walls = new GameObject("Walls");

        foreach (var go in scene.GetRootGameObjects())
        {
            if (go == blocks || go == walls) continue;

            if (go.name.StartsWith("Block"))
            {
                go.tag = "Block";
                if (go.GetComponent<BoxCollider2D>() == null) go.AddComponent<BoxCollider2D>();
                go.transform.SetParent(blocks.transform, true);
            }
            else if (go.name.StartsWith("wall"))
            {
                go.tag = "Untagged";
                go.transform.SetParent(walls.transform, true);
            }
        }

        ConfigurarNivel("1", "Level2", 6f);
        EditorSceneManager.SaveScene(scene, Folder + "Level1.unity");
    }

    static void CrearNivelGrid(string nivel, string numero, string siguiente, float velocidad,
                               int filas, int columnas, float sepX, float sepY, float yInicial)
    {
        var scene = EditorSceneManager.OpenScene(Folder + "Level1.unity", OpenSceneMode.Single);
        var blocks = GameObject.Find("Blocks").transform;

        // Se toma el sprite y material de cada color de bloque del nivel 1
        string[] colores = { "BlockRed", "BlockYellow", "BlockGreen", "BlockBlue", "BlockPurple", "BlockGrey" };
        var nombres = new List<string>();
        var sprites = new List<Sprite>();
        var materiales = new List<Material>();
        foreach (var color in colores)
        {
            foreach (Transform t in blocks)
            {
                if (t.name != color) continue;
                var sr = t.GetComponent<SpriteRenderer>();
                nombres.Add(color); sprites.Add(sr.sprite); materiales.Add(sr.sharedMaterial);
                break;
            }
        }

        for (int i = blocks.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(blocks.GetChild(i).gameObject);

        float xInicial = -(columnas - 1) * sepX / 2f;
        for (int f = 0; f < filas; f++)
        {
            int k = f % sprites.Count;
            for (int c = 0; c < columnas; c++)
            {
                var go = new GameObject(nombres[k] + " (" + f + "," + c + ")");
                go.tag = "Block";
                go.transform.SetParent(blocks, false);
                go.transform.position = new Vector3(xInicial + c * sepX, yInicial - f * sepY, 0f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprites[k];
                sr.sharedMaterial = materiales[k];
                go.AddComponent<BoxCollider2D>();
            }
        }

        ConfigurarNivel(numero, siguiente, velocidad);
        EditorSceneManager.SaveScene(scene, Folder + nivel + ".unity");
    }

    static void ConfigurarNivel(string numero, string siguiente, float velocidad)
    {
        var player = GameObject.Find("Player");
        player.tag = "Untagged";

        var ball = GameObject.Find("ball_0");
        var rb = ball.GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.None;

        var bm = ball.GetComponent<BallMovement>();
        if (bm == null) bm = ball.AddComponent<BallMovement>();
        if (ball.GetComponent<BallCollision>() == null) ball.AddComponent<BallCollision>();
        var so = new SerializedObject(bm);
        so.FindProperty("speed").floatValue = velocidad;
        so.FindProperty("player").objectReferenceValue = player.transform;
        so.ApplyModifiedPropertiesWithoutUndo();

        // Zona invisible debajo de la barra: si la pelota entra, se pierde
        var death = GameObject.Find("DeathZone");
        if (death == null)
        {
            death = new GameObject("DeathZone");
            var box = death.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(22f, 1f);
            death.transform.position = new Vector3(0f, -5.8f, 0f);
        }

        var gmGo = GameObject.Find("GameManager");
        if (gmGo == null) gmGo = new GameObject("GameManager");
        var gm = gmGo.GetComponent<GameManager>();
        if (gm == null) gm = gmGo.AddComponent<GameManager>();
        var gso = new SerializedObject(gm);
        gso.FindProperty("nextScene").stringValue = siguiente;
        gso.ApplyModifiedPropertiesWithoutUndo();

        // HUD con el numero de nivel
        var hud = GameObject.Find("HUD");
        if (hud == null)
        {
            var canvas = CrearCanvas("HUD");
            CrearTexto(canvas.transform, "NivelTexto", "", 42, Color.white,
                       new Vector2(0f, 1f), new Vector2(160f, -50f), new Vector2(300f, 70f));
            hud = canvas.gameObject;
        }
        hud.transform.Find("NivelTexto").GetComponent<Text>().text = "NIVEL " + numero;

        AgregarHUDRemedial(gm, hud.transform);
    }

    // ---------- Remedial: textos de vidas y velocidad ----------

    [MenuItem("BreakBlock/Agregar HUD Remedial (vidas y velocidad)")]
    public static void AgregarRemedialANiveles()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        foreach (var nivel in new[] { "Level1", "Level2", "Level3" })
        {
            var scene = EditorSceneManager.OpenScene(Folder + nivel + ".unity", OpenSceneMode.Single);
            var gmGo = GameObject.Find("GameManager");
            var gm = gmGo != null ? gmGo.GetComponent<GameManager>() : null;
            var hud = GameObject.Find("HUD");
            if (gm == null || hud == null)
            {
                Debug.LogError("Falta GameManager o HUD en " + nivel);
                continue;
            }
            AgregarHUDRemedial(gm, hud.transform);
            EditorSceneManager.SaveScene(scene);
        }

        EditorSceneManager.OpenScene(Folder + "MainMenu.unity");
        EditorUtility.DisplayDialog("BreakBlock", "Textos de VIDAS y VELOCIDAD agregados a los 3 niveles.", "OK");
    }

    static void AgregarHUDRemedial(GameManager gm, Transform hud)
    {
        var vidas = hud.Find("VidasTexto");
        if (vidas == null)
            vidas = CrearTexto(hud, "VidasTexto", "VIDAS: 3", 42, new Color(1f, 0.45f, 0.45f),
                               new Vector2(1f, 1f), new Vector2(-180f, -50f), new Vector2(340f, 70f)).transform;

        var velocidad = hud.Find("VelocidadTexto");
        if (velocidad == null)
            velocidad = CrearTexto(hud, "VelocidadTexto", "VELOCIDAD: 0.0", 36, new Color(1f, 0.9f, 0.4f),
                                   new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(500f, 70f)).transform;

        var so = new SerializedObject(gm);
        so.FindProperty("livesText").objectReferenceValue = vidas.GetComponent<Text>();
        so.FindProperty("speedText").objectReferenceValue = velocidad.GetComponent<Text>();
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------- Interfaces ----------

    static void CrearMenuPrincipal()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CrearCamara(new Color(0.05f, 0.07f, 0.18f));
        var menu = new GameObject("MenuManager").AddComponent<MenuManager>();
        CrearEventSystem();

        var canvas = CrearCanvas("Canvas");
        CrearTexto(canvas.transform, "Titulo", "BREAK BLOCK", 120, Color.white,
                   new Vector2(0.5f, 0.5f), new Vector2(0f, 220f), new Vector2(1200f, 160f));
        CrearBoton(canvas.transform, "BotonJugar", "JUGAR", new Vector2(0f, 0f), menu.Jugar);
        CrearBoton(canvas.transform, "BotonSalir", "SALIR", new Vector2(0f, -130f), menu.Salir);
        CrearTexto(canvas.transform, "Instrucciones", "Flechas / A-D: mover   |   ESPACIO: lanzar", 32,
                   new Color(0.8f, 0.8f, 0.8f), new Vector2(0.5f, 0f), new Vector2(0f, 80f), new Vector2(1200f, 60f));

        EditorSceneManager.SaveScene(scene, Folder + "MainMenu.unity");
    }

    static void CrearGameOver()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CrearCamara(new Color(0.15f, 0.02f, 0.05f));
        var menu = new GameObject("MenuManager").AddComponent<MenuManager>();
        CrearEventSystem();

        var canvas = CrearCanvas("Canvas");
        CrearTexto(canvas.transform, "Titulo", "GAME OVER", 130, new Color(1f, 0.3f, 0.3f),
                   new Vector2(0.5f, 0.5f), new Vector2(0f, 220f), new Vector2(1200f, 160f));
        CrearBoton(canvas.transform, "BotonReintentar", "REINTENTAR", new Vector2(0f, 0f), menu.Jugar);
        CrearBoton(canvas.transform, "BotonMenu", "MENU PRINCIPAL", new Vector2(0f, -130f), menu.IrAlMenu);

        EditorSceneManager.SaveScene(scene, Folder + "GameOver.unity");
    }

    // ---------- Utilidades ----------

    static Font Fuente => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    static void CrearCamara(Color fondo)
    {
        var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        go.tag = "MainCamera";
        go.transform.position = new Vector3(0f, 0f, -10f);
        var cam = go.GetComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = fondo;
    }

    static void CrearEventSystem()
    {
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    static Canvas CrearCanvas(string nombre)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    static Text CrearTexto(Transform padre, string nombre, string texto, int tamano, Color color,
                           Vector2 ancla, Vector2 posicion, Vector2 medida)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(padre, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = ancla;
        rt.anchorMax = ancla;
        rt.anchoredPosition = posicion;
        rt.sizeDelta = medida;
        var t = go.GetComponent<Text>();
        t.text = texto;
        t.font = Fuente;
        t.fontSize = tamano;
        t.color = color;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    static void CrearBoton(Transform padre, string nombre, string etiqueta, Vector2 posicion,
                           UnityEngine.Events.UnityAction accion)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(padre, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = posicion;
        rt.sizeDelta = new Vector2(420f, 95f);
        var img = go.GetComponent<Image>();
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        img.color = new Color(0.2f, 0.55f, 1f);
        UnityEventTools.AddPersistentListener(go.GetComponent<Button>().onClick, accion);
        CrearTexto(go.transform, "Text", etiqueta, 42, Color.white,
                   new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420f, 95f));
    }
}
