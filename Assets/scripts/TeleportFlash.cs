using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TeleportFlash : MonoBehaviour
{
    [Range(0f, 1f)] public float intensidad = 0.9f;
    public float duracionFade = 0.2f;

    private Image panel;

    void Awake()
    {
        GameObject canvasGO = new GameObject("_FlashOverlay");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;
        canvasGO.AddComponent<CanvasScaler>();

        GameObject panelGO = new GameObject("Panel");
        panelGO.transform.SetParent(canvasGO.transform, false);
        panel = panelGO.AddComponent<Image>();
        panel.color = new Color(1f, 1f, 1f, 0f);
        panel.raycastTarget = false;

        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    public void Disparar()
    {
        StopAllCoroutines();
        StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        panel.color = new Color(1f, 1f, 1f, intensidad);
        yield return null;

        float t = 0f;
        while (t < duracionFade)
        {
            t += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(intensidad, 0f, t / duracionFade);
            panel.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        panel.color = new Color(1f, 1f, 1f, 0f);
    }
}
