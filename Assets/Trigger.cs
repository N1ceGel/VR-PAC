using UnityEngine;

public class Trigger : MonoBehaviour
{
    [Header("Точка, в которую примагничивается миска")]
    [SerializeField] private Transform snapPoint;

    [Header("Тег миски (должен совпадать с тегом Bowl)")]
    [SerializeField] private string bowlTag = "Bowl";

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что в триггер вошла именно миска
        if (!string.IsNullOrEmpty(bowlTag) && !other.CompareTag(bowlTag))
            return;

        // Пытаемся получить компонент Bowl (на всякий случай дополнительная проверка)
        Bowl bowl = other.GetComponentInParent<Bowl>();
        if (bowl == null)
            return;

        Transform bowlTransform = bowl.transform;

        // Если задана точка привязки — используем её, иначе примагничиваем к самому триггеру
        Transform target = snapPoint != null ? snapPoint : transform;

        // Отключаем XRGrabInteractable, чтобы миску больше нельзя было взять руками
        if (bowl.grab != null)
        {
            bowl.grab.enabled = false; // завершит текущий захват, если она сейчас в руках
            bowl.isGrabbed = false;
        }

        // Примагничивание позиции и поворота
        bowlTransform.position = target.position;
        bowlTransform.rotation = target.rotation;

        // Делаем миску дочерней объекту точки, чтобы она "лежала" на зоне
        bowlTransform.SetParent(target);

        GameObject.FindObjectOfType<TutorialManager>().HideHint();
    }
} 
