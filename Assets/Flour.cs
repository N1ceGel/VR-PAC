using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Collections;

public class Flour : MonoBehaviour
{
    [Header("Настройки дозировки")]
    [Tooltip("Требуемое количество муки (в единицах времени наливания)")]
    public float requiredAmount = 3f;
    
    [Tooltip("Допуск для достижения нормы (±)")]
    public float tolerance = 0.2f;
    
    [Tooltip("Скорость наливания муки (единиц в секунду)")]
    public float pourRate = 1f;
    
    [Header("Настройки наклона")]
    [Tooltip("Минимальный угол наклона для начала наливания (в градусах от вертикали)")]
    public float tiltAngleThreshold = 30f;
    
    [Tooltip("Максимальное расстояние до миски для активации")]
    public float maxDistanceToBowl = 0.5f;
    
    [Header("Визуальные эффекты")]
    [Tooltip("Система частиц для эффекта муки")]
    public ParticleSystem flourParticles;
    
    [Tooltip("Точка выхода частиц (если не назначена, используется позиция объекта)")]
    public Transform particleSpawnPoint;
    
    [Header("UI Индикатор")]
    [Tooltip("Canvas для отображения прогресс-бара")]
    public Canvas progressCanvas;
    
    [Tooltip("Изображение заполнения прогресс-бара")]
    public Image progressBarFill;
    
    [Tooltip("Фоновое изображение прогресс-бара")]
    public Image progressBarBackground;
    
    [Tooltip("Цвет прогресс-бара во время заполнения")]
    public Color normalColor = Color.white;
    
    [Tooltip("Цвет прогресс-бара при достижении нормы")]
    public Color successColor = Color.green;
    
    [Tooltip("Смещение UI относительно объекта муки")]
    public Vector3 uiOffset = new Vector3(0, 0.3f, 0);
    
    // Приватные переменные
    private float currentAmount = 0f;
    private bool isPouring = false;
    private bool isNearBowl = false;
    private Bowl targetBowl = null;
    private XRGrabInteractable grabInteractable;
    private bool isGrabbed = false;
    private Coroutine pouringCoroutine;
    
    void Start()
    {
        // Получаем компонент для захвата
        grabInteractable = GetComponent<XRGrabInteractable>();
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrab);
            grabInteractable.selectExited.AddListener(OnRelease);
        }
        
        // Инициализация системы частиц
        if (flourParticles != null)
        {
            var main = flourParticles.main;
            main.loop = false;
            flourParticles.Stop();
        }
        else
        {
            Debug.LogWarning("Flour: Система частиц не назначена!");
        }
        
        // Инициализация UI
        InitializeUI();
    }
    
    void InitializeUI()
    {
        // Если Canvas не назначен, создаем его
        if (progressCanvas == null)
        {
            GameObject canvasObj = new GameObject("FlourProgressCanvas");
            canvasObj.transform.SetParent(transform);
            canvasObj.transform.localPosition = uiOffset;
            canvasObj.transform.localRotation = Quaternion.identity;
            
            progressCanvas = canvasObj.AddComponent<Canvas>();
            progressCanvas.renderMode = RenderMode.WorldSpace;
            progressCanvas.worldCamera = Camera.main;
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.scaleFactor = 0.001f;
            
            // Создаем фоновое изображение
            GameObject bgObj = new GameObject("Background");
            bgObj.transform.SetParent(canvasObj.transform, false);
            progressBarBackground = bgObj.AddComponent<Image>();
            progressBarBackground.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            
            RectTransform bgRect = progressBarBackground.GetComponent<RectTransform>();
            bgRect.sizeDelta = new Vector2(200, 20);
            bgRect.anchoredPosition = Vector2.zero;
            
            // Создаем заполнение
            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(bgObj.transform, false);
            progressBarFill = fillObj.AddComponent<Image>();
            progressBarFill.color = normalColor;
            progressBarFill.type = Image.Type.Filled;
            progressBarFill.fillMethod = Image.FillMethod.Horizontal;
            
            RectTransform fillRect = progressBarFill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;
            fillRect.anchoredPosition = Vector2.zero;
        }
        
        // Скрываем UI изначально
        if (progressCanvas != null)
        {
            progressCanvas.gameObject.SetActive(false);
        }
    }
    
    void Update()
    {
        // Обновляем позицию UI, чтобы он следовал за объектом
        if (progressCanvas != null && progressCanvas.gameObject.activeSelf)
        {
            progressCanvas.transform.position = transform.position + transform.TransformDirection(uiOffset);
            progressCanvas.transform.LookAt(Camera.main.transform);
            progressCanvas.transform.Rotate(0, 180, 0);
        }
        
        // Проверяем наклон и близость к миске
        if (isGrabbed && isNearBowl && targetBowl != null)
        {
            CheckPouringConditions();
        }
        else if (isPouring)
        {
            StopPouring();
        }
    }
    
    void CheckPouringConditions()
    {
        // Вычисляем угол наклона (от вертикали)
        float tiltAngle = Vector3.Angle(transform.up, Vector3.up);
        
        // Проверяем расстояние до миски
        float distanceToBowl = Vector3.Distance(transform.position, targetBowl.transform.position);
        
        // Если пакет наклонен достаточно и близко к миске - начинаем наливать
        if (tiltAngle > tiltAngleThreshold && distanceToBowl <= maxDistanceToBowl)
        {
            if (!isPouring)
            {
                StartPouring();
            }
        }
        else
        {
            if (isPouring)
            {
                StopPouring();
            }
        }
    }
    
    void StartPouring()
    {
        isPouring = true;
        
        // Запускаем систему частиц
        if (flourParticles != null)
        {
            // Устанавливаем позицию частиц
            if (particleSpawnPoint != null)
            {
                flourParticles.transform.position = particleSpawnPoint.position;
            }
            else
            {
                flourParticles.transform.position = transform.position;
            }
            
            // Направляем частицы вниз
            var shape = flourParticles.shape;
            shape.rotation = transform.eulerAngles;
            
            flourParticles.Play();
        }
        
        // Показываем UI
        if (progressCanvas != null)
        {
            progressCanvas.gameObject.SetActive(true);
        }
        
        // Запускаем корутину наливания
        if (pouringCoroutine != null)
        {
            StopCoroutine(pouringCoroutine);
        }
        pouringCoroutine = StartCoroutine(PourFlour());
    }
    
    void StopPouring()
    {
        isPouring = false;
        
        // Останавливаем систему частиц
        if (flourParticles != null)
        {
            flourParticles.Stop();
        }
        
        // Останавливаем корутину
        if (pouringCoroutine != null)
        {
            StopCoroutine(pouringCoroutine);
            pouringCoroutine = null;
        }
        
        // Скрываем UI, если не достигнута норма
        if (progressCanvas != null && !IsAmountReached())
        {
            progressCanvas.gameObject.SetActive(false);
        }
    }
    
    IEnumerator PourFlour()
    {
        while (isPouring && currentAmount < requiredAmount + tolerance)
        {
            // Увеличиваем количество муки
            currentAmount += pourRate * Time.deltaTime;
            currentAmount = Mathf.Clamp(currentAmount, 0f, requiredAmount + tolerance);
            
            // Обновляем прогресс-бар
            UpdateProgressBar();
            
            yield return null;
        }
        
        // Если достигнута норма - подсвечиваем зеленым
        if (IsAmountReached())
        {
            OnAmountReached();
        }
    }
    
    void UpdateProgressBar()
    {
        if (progressBarFill != null)
        {
            // Вычисляем прогресс (0 до 1)
            float progress = currentAmount / (requiredAmount + tolerance);
            progressBarFill.fillAmount = progress;
            
            // Меняем цвет в зависимости от достижения нормы
            if (IsAmountReached())
            {
                progressBarFill.color = successColor;
            }
            else
            {
                progressBarFill.color = normalColor;
            }
        }
    }
    
    bool IsAmountReached()
    {
        return currentAmount >= (requiredAmount - tolerance) && 
               currentAmount <= (requiredAmount + tolerance);
    }
    
    void OnAmountReached()
    {
        // Подсвечиваем зеленым
        if (progressBarFill != null)
        {
            progressBarFill.color = successColor;
        }
        
        Debug.Log($"Муки достаточно! Текущее количество: {currentAmount:F2}, Требуется: {requiredAmount:F2} ± {tolerance:F2}");
        
        // Можно добавить дополнительные эффекты (звук, анимация и т.д.)
    }
    
    void OnTriggerEnter(Collider other)
    {
        // Проверяем, что это миска
        Bowl bowl = other.GetComponent<Bowl>();
        if (bowl != null)
        {
            isNearBowl = true;
            targetBowl = bowl;
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        Bowl bowl = other.GetComponent<Bowl>();
        if (bowl != null && bowl == targetBowl)
        {
            isNearBowl = false;
            targetBowl = null;
            StopPouring();
        }
    }
    
    private void OnGrab(SelectEnterEventArgs args)
    {
        isGrabbed = true;
        Debug.Log("Пакет муки взят");
    }
    
    private void OnRelease(SelectExitEventArgs args)
    {
        isGrabbed = false;
        StopPouring();
        Debug.Log("Пакет муки отпущен");
    }
    
    // Метод для сброса количества (можно вызвать извне)
    public void ResetAmount()
    {
        currentAmount = 0f;
        UpdateProgressBar();
        if (progressBarFill != null)
        {
            progressBarFill.color = normalColor;
        }
    }
    
    // Метод для получения текущего количества
    public float GetCurrentAmount()
    {
        return currentAmount;
    }
    
    // Метод для проверки, достигнута ли норма
    public bool IsRequiredAmountReached()
    {
        return IsAmountReached();
    }
}
