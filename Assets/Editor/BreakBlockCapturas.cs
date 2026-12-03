using System;
using System.IO;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

// Herramienta para tomar capturas de la ventana de Unity (para el manual).
// Guarda PNG en la carpeta "Capturas" junto a Assets.
public static class BreakBlockCapturas
{
    static double hora;
    static bool pantallaCompleta;

    [MenuItem("BreakBlock/Captura ventana de Unity")]
    static void CapturaVentana() { Programar(false, 0.6); }

    [MenuItem("BreakBlock/Captura pantalla completa (en 4 s)")]
    static void CapturaPantalla() { Programar(true, 4.0); }

    static void Programar(bool completa, double retraso)
    {
        pantallaCompleta = completa;
        hora = EditorApplication.timeSinceStartup + retraso;
        EditorApplication.update -= Revisar;
        EditorApplication.update += Revisar;
    }

    static void Revisar()
    {
        if (EditorApplication.timeSinceStartup < hora) return;
        EditorApplication.update -= Revisar;

        float ppp = EditorGUIUtility.pixelsPerPoint;
        Rect r;
        if (pantallaCompleta)
            r = new Rect(0, 0, Screen.currentResolution.width, Screen.currentResolution.height);
        else
        {
            Rect p = EditorGUIUtility.GetMainWindowPosition();
            r = new Rect(p.x * ppp, p.y * ppp, p.width * ppp, p.height * ppp);
        }

        int w = (int)r.width, h = (int)r.height;
        Color[] px = InternalEditorUtility.ReadScreenPixel(r.position, w, h);
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.SetPixels(px);
        tex.Apply();

        Directory.CreateDirectory("Capturas");
        string ruta = "Capturas/captura_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
        File.WriteAllBytes(ruta, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
        Debug.Log("Captura guardada: " + ruta);
    }
}
