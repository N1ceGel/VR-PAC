
using UnityEngine;

public static class HighlightHelper
{
    // Предполагаем, что у объекта есть Renderer[] (простая версия)
    public static void SetHighlight(GameObject go, bool on)
    {
        var rends = go.GetComponentsInChildren<Renderer>();
        foreach (var r in rends)
        {
            foreach (var m in r.materials)
            {
                if (on)
                {
                    if (m.HasProperty("_EmissionColor"))
                    {
                        m.EnableKeyword("_EMISSION");
                        m.SetColor("_EmissionColor", Color.white * 0.8f);
                    }
                }
                else
                {
                    if (m.HasProperty("_EmissionColor"))
                    {
                        m.SetColor("_EmissionColor", Color.black);
                        m.DisableKeyword("_EMISSION");
                    }
                }
            }
        }
    }
}
