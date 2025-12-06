using UnityEngine;

public class Testo : MonoBehaviour
{
    private bool isMixing = false;
    private float mixSpeedMultiplier = 50f; // Множитель скорости вращения
    private float currentRotation = 0f;
    public int rotationCount = 0; // Счетчик оборотов теста
    private const int maxRotations = 20; // Максимальное количество оборотов для завершения перемешивания
    
    private Transform spoonTransform; // Трансформ ложки
    private Vector3 previousSpoonPosition; // Предыдущая позиция ложки
    private bool hasPreviousPosition = false; // Флаг наличия предыдущей позиции
    
    private Renderer objectRenderer; // Рендерер объекта для изменения цвета материала
    private Color originalColor; // Исходный цвет материала
    private bool colorChanged = false; // Флаг изменения цвета

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Получаем компонент Renderer
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer != null && objectRenderer.material != null)
        {
            // Сохраняем исходный цвет материала
            originalColor = objectRenderer.material.color;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Вращение теста во время перемешивания
        if (isMixing && spoonTransform != null && hasPreviousPosition && rotationCount < maxRotations)
        {
            // Вычисляем скорость движения ложки
            Vector3 currentSpoonPosition = spoonTransform.position;
            Vector3 movement = currentSpoonPosition - previousSpoonPosition;
            float spoonSpeed = movement.magnitude / Time.deltaTime; // Скорость ложки в единицах/сек
            
            // Вращаем тесто в зависимости от скорости движения ложки
            currentRotation += spoonSpeed * mixSpeedMultiplier * Time.deltaTime;
            transform.rotation = Quaternion.Euler(0, currentRotation, 0);
            
            // Отслеживаем полные обороты (360 градусов)
            if (currentRotation >= 90f)
            {
                rotationCount += (int)(currentRotation / 90f);
                currentRotation = currentRotation % 90f; // Оставляем остаток от деления
                Debug.Log($"Оборот теста: {rotationCount}/{maxRotations}");
                
                // Если достигнуто максимальное количество оборотов, останавливаем перемешивание
                if (rotationCount >= maxRotations)
                {
                    isMixing = false;
                    Debug.Log("Перемешивание завершено! Достигнуто 20 оборотов.");
                    
                    // Изменяем цвет материала на оранжевый
                    if (objectRenderer != null && objectRenderer.material != null && !colorChanged)
                    {
                        objectRenderer.material.color = new Color(1f, 0.5f, 0f); // Оранжевый цвет (RGB: 255, 128, 0)
                        colorChanged = true;
                        Debug.Log("Цвет материала изменен на оранжевый");
                    }
                }
            }
            
            // Сохраняем текущую позицию как предыдущую для следующего кадра
            previousSpoonPosition = currentSpoonPosition;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Spoon"))
        {
            // Сбрасываем счетчик оборотов при начале нового перемешивания
            if (rotationCount >= maxRotations)
            {
                rotationCount = 0;
                currentRotation = 0f;
                
                // Возвращаем исходный цвет материала
                if (objectRenderer != null && objectRenderer.material != null && colorChanged)
                {
                    objectRenderer.material.color = originalColor;
                    colorChanged = false;
                }
            }
            
            isMixing = true;
            spoonTransform = other.transform;
            previousSpoonPosition = spoonTransform.position;
            hasPreviousPosition = true;
            Debug.Log("Началось перемешивание теста");
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Spoon"))
        {
            // Обновляем позицию ложки, если она изменилась
            if (spoonTransform != other.transform)
            {
                spoonTransform = other.transform;
                previousSpoonPosition = spoonTransform.position;
                hasPreviousPosition = true;
            }
            
            // Если по какой-то причине мы потеряли предыдущую позицию, восстанавливаем её
            if (!hasPreviousPosition && spoonTransform != null)
            {
                previousSpoonPosition = spoonTransform.position;
                hasPreviousPosition = true;
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Spoon"))
        {
            isMixing = false;
            spoonTransform = null;
            hasPreviousPosition = false;
            Debug.Log("Перемешивание остановлено");
        }
    }
}
