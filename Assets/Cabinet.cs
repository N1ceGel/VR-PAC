using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using System.Collections.Generic;
using UnityEngine.UI;

[System.Serializable]
public class CabinetItem
{
    public GameObject prefab;
    public Sprite icon;
    public string itemName;
}

public class Cabinet : MonoBehaviour
{
    [Header("Префабы для шкафа")]
    [Tooltip("Список префабов, которые можно достать из шкафа")]
    public List<CabinetItem> availableItems = new List<CabinetItem>();

    [Header("UI настройки")]
    [Tooltip("Кнопки готового UI (по порядку как в списке availableItems)")]
    public List<Button> itemButtons = new List<Button>();
    
    [Tooltip("Canvas с UI интерфейсом шкафа")]
    public Canvas cabinetUI;
    
    [Tooltip("Расстояние от шкафа до UI")]
    public float uiDistance = 1.5f;
    
    [Tooltip("Высота UI над шкафом")]
    public float uiHeight = 0.5f;

    [Header("Настройки спавна")]
    [Tooltip("Смещение объекта при спавне в руке")]
    public Vector3 spawnOffset = Vector3.zero;

    [Header("Настройки триггера")]
    [Tooltip("Индекс кнопки, которая будет нажиматься при срабатывании внешнего триггера (Trig/Trigger)")]
    public int triggerButtonIndex = 0;

    [Header("Точка спавна предметов")]
    [Tooltip("Точка, в которой будут появляться предметы из шкафа")]
    public Transform spawnPoint;

    private XRSimpleInteractable simpleInteractable;
    private Camera playerCamera;
    

    void Start()
    {
        // Получаем или добавляем компонент для взаимодействия
        simpleInteractable = GetComponent<XRSimpleInteractable>();
        if (simpleInteractable == null)
        {
            simpleInteractable = gameObject.AddComponent<XRSimpleInteractable>();
        }

        // Подписываемся на события взаимодействия
        simpleInteractable.selectEntered.AddListener(OnCabinetInteracted);
        simpleInteractable.selectExited.AddListener(OnCabinetInteractionEnded);

        // Находим камеру игрока
        playerCamera = Camera.main;
        if (playerCamera == null)
        {
            playerCamera = FindFirstObjectByType<Camera>();
        }

        // Скрываем UI по умолчанию
        if (cabinetUI != null)
        {
            cabinetUI.gameObject.SetActive(false);
        }

        // Настраиваем уже существующие кнопки интерфейса
        SetupExistingButtons();
    }

    void OnDestroy()
    {
        // Отписываемся от событий
        if (simpleInteractable != null)
        {
            simpleInteractable.selectEntered.RemoveListener(OnCabinetInteracted);
            simpleInteractable.selectExited.RemoveListener(OnCabinetInteractionEnded);
        }
    }

    private void OnCabinetInteracted(SelectEnterEventArgs args)
    {
        ShowCabinetUI();
    }

    private void OnCabinetInteractionEnded(SelectExitEventArgs args)
    {
        // Можно оставить UI открытым или закрыть при отпускании
        // HideCabinetUI();
    }

    private void ShowCabinetUI()
    {
        if (cabinetUI == null)
        {
            Debug.LogWarning("Cabinet UI не назначен!");
            return;
        }

        // Показываем UI
        cabinetUI.gameObject.SetActive(true);

        // Позиционируем UI перед игроком
        if (playerCamera != null)
        {
            Vector3 uiPosition = transform.position + Vector3.up * uiHeight;
            Vector3 directionToPlayer = (playerCamera.transform.position - transform.position).normalized;
            directionToPlayer.y = 0; // Убираем вертикальную составляющую
            uiPosition += directionToPlayer * uiDistance;
            
            cabinetUI.transform.position = uiPosition;
            cabinetUI.transform.LookAt(playerCamera.transform);
            cabinetUI.transform.Rotate(0, 180, 0); // Разворачиваем UI лицом к игроку
        }

        // Обновляем иконки на готовых кнопках (на случай изменения списка предметов)
        SetupExistingButtons();
    }

    public void HideCabinetUI()
    {
        if (cabinetUI != null)
        {
            cabinetUI.gameObject.SetActive(false);
        }

        // Ничего не удаляем, так как используем готовый UI
    }

    /// <summary>
    /// Настройка уже существующих кнопок на Canvas.
    /// Предполагается, что список itemButtons сопоставлен по индексу со списком availableItems.
    /// </summary>
    private void SetupExistingButtons()
    {
        if (itemButtons == null || itemButtons.Count == 0)
        {
            Debug.LogWarning("Список itemButtons пуст. Назначьте кнопки в инспекторе.");
            return;
        }

        int count = Mathf.Min(itemButtons.Count, availableItems.Count);

        for (int i = 0; i < count; i++)
        {
            Button btn = itemButtons[i];
            if (btn == null)
            {
                Debug.LogWarning($"Кнопка с индексом {i} не назначена.");
                continue;
            }

            // Сбрасываем предыдущие события, чтобы не дублировать слушатели
            btn.onClick.RemoveAllListeners();

            int itemIndex = i;
            btn.onClick.AddListener(() => OnItemSelected(itemIndex));

            // Пытаемся найти Image для иконки на кнопке
            Image iconImage = btn.GetComponentInChildren<Image>();
            if (iconImage != null && availableItems[i].icon != null)
            {
                iconImage.sprite = availableItems[i].icon;
                iconImage.preserveAspect = true;
            }
        }
    }

    private void OnItemSelected(int itemIndex)
    {
        Debug.Log($"Предмет {availableItems[itemIndex].itemName} выбран");
        
        if (itemIndex < 0 || itemIndex >= availableItems.Count)
        {
            Debug.LogError($"Неверный индекс предмета: {itemIndex}");
            return;
        }

        if (availableItems[itemIndex].prefab == null)
        {
            Debug.LogError($"Префаб для предмета {itemIndex} не назначен!");
            return;
        }

        // Спавним объект в заданной точке
        SpawnItemAtPoint(availableItems[itemIndex].prefab);

        // Скрываем UI после выбора
        HideCabinetUI();

        
    }

    private void SpawnItemAtPoint(GameObject prefab)
    {
        // Определяем позицию и поворот спавна
        Vector3 position;
        Quaternion rotation;

        if (spawnPoint != null)
        {
            position = spawnPoint.position + spawnOffset;
            rotation = spawnPoint.rotation;
        }
        else
        {
            // Если точка не назначена – спавним относительно шкафа
            position = transform.position + spawnOffset;
            rotation = transform.rotation;
            Debug.LogWarning("Точка спавна не назначена, используется позиция шкафа");
        }

        // Создаем объект в заданной точке
        GameObject spawnedObject = Instantiate(prefab, position, rotation);

        // Добавляем компонент XRGrabInteractable, чтобы объект можно было взять в руку
        XRGrabInteractable grabInteractable = spawnedObject.GetComponent<XRGrabInteractable>();
        if (grabInteractable == null)
        {
            grabInteractable = spawnedObject.AddComponent<XRGrabInteractable>();
        }

        Debug.Log($"Объект {prefab.name} создан в точке спавна");
    }

    /// <summary>
    /// Внешний вызов из триггера (Trigger / Trig) для нажатия кнопки шкафа.
    /// Можно повесить на UnityEvent триггера или вызвать из другого скрипта.
    /// При необходимости открывает UI, затем эмулирует нажатие выбранной кнопки.
    /// </summary>
    public void PressButtonFromTrigger()
    {
        if (cabinetUI == null)
        {
            Debug.LogWarning("Cabinet UI не назначен, нажатие из триггера невозможно.");
            return;
        }

        // Если интерфейс ещё не открыт – открываем
        if (!cabinetUI.gameObject.activeSelf)
        {
            ShowCabinetUI();
        }

        // Проверяем список кнопок
        if (itemButtons == null || itemButtons.Count == 0)
        {
            Debug.LogWarning("Список кнопок itemButtons пуст – нечего нажимать из триггера.");
            return;
        }

        // Проверяем индекс кнопки
        if (triggerButtonIndex < 0 || triggerButtonIndex >= itemButtons.Count)
        {
            Debug.LogError($"Неверный triggerButtonIndex: {triggerButtonIndex}. Допустимый диапазон: 0..{itemButtons.Count - 1}");
            return;
        }

        Button btn = itemButtons[triggerButtonIndex];
        if (btn == null)
        {
            Debug.LogWarning($"Кнопка с индексом {triggerButtonIndex} не назначена.");
            return;
        }

        // Эмулируем нажатие кнопки – сработают все подписчики onClick
        btn.onClick.Invoke();
    }
}
