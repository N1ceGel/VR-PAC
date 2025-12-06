using UnityEngine;

/// <summary>
/// Подсвеченная зона на столе, в которую игрок ставит миску.
/// Скрипт меняет цвет/эмиссию материала и реагирует на вход миски в триггер.
/// </summary>
[RequireComponent(typeof(Collider))]
public class Zona : MonoBehaviour
{
    [Header("Объект подсветки")]
    [SerializeField] private Renderer zoneRenderer;

    [Header("Цвета состояния")]
    [SerializeField] private Color idleColor = new Color(0.05f, 0.45f, 1f, 0.2f);
    [SerializeField] private Color occupiedColor = new Color(0.2f, 0.85f, 0.4f, 0.6f);

    [Header("Анимация")]
    [SerializeField] private bool pulseWhenEmpty = true;
    [SerializeField] private float pulseSpeed = 2.5f;

    [Header("Определение миски")]
    [SerializeField] private string bowlTag = "Bowl";
    [SerializeField] private LayerMask detectionLayers = ~0;

    private static readonly int ColorProperty = Shader.PropertyToID("_Color");
    private static readonly int EmissionProperty = Shader.PropertyToID("_EmissionColor");

    private Material zoneMaterialInstance;
    private bool bowlInside;

    private void Awake()
    {
        // Находим Renderer для подсветки
        if (zoneRenderer == null)
        {
            zoneRenderer = GetComponentInChildren<Renderer>();
        }

        if (zoneRenderer != null)
        {
            zoneMaterialInstance = zoneRenderer.material; // создаём копию, чтобы не менять материал глобально
            ApplyColor(idleColor);
        }
        else
        {
            Debug.LogWarning($"{nameof(Zona)}: Не найден Renderer зоны подсветки.");
        }

        // Настраиваем коллайдер как триггер
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void Update()
    {
        if (zoneMaterialInstance == null)
        {
            return;
        }

        if (bowlInside)
        {
            ApplyColor(occupiedColor);
            return;
        }

        if (pulseWhenEmpty)
        {
            float t = Mathf.Sin(Time.time * pulseSpeed) * 0.5f + 0.5f;
            ApplyColor(Color.Lerp(idleColor, occupiedColor, t));
        }
        else
        {
            ApplyColor(idleColor);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsDetectedBowl(other))
        {
            bowlInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (IsDetectedBowl(other))
        {
            bowlInside = false;
        }
    }

    private bool IsDetectedBowl(Collider other)
    {
        if (((1 << other.gameObject.layer) & detectionLayers.value) == 0)
        {
            return false;
        }

        if (string.IsNullOrEmpty(bowlTag))
        {
            return true;
        }

        return other.CompareTag(bowlTag);
    }

    private void ApplyColor(Color color)
    {
        if (zoneMaterialInstance == null)
        {
            return;
        }

        if (zoneMaterialInstance.HasProperty(ColorProperty))
        {
            zoneMaterialInstance.SetColor(ColorProperty, color);
        }

        if (zoneMaterialInstance.HasProperty(EmissionProperty))
        {
            zoneMaterialInstance.EnableKeyword("_EMISSION");
            zoneMaterialInstance.SetColor(EmissionProperty, color);
        }
    }
}