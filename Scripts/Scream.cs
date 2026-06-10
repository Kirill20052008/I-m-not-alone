using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BlinkingImage : MonoBehaviour
{
    [Header("Настройки")]
    public GameObject targetObject;        // Объект для появления (картинка)
    public float minDelay = 40f;            // Минимальная задержка между появлениями (40 сек)
    public float maxDelay = 60f;            // Максимальная задержка между появлениями (60 сек)
    public float visibleDuration = 1f;      // Сколько секунд объект виден (1 сек)

    [Header("Звук")]
    public AudioSource appearSound;         // Звук при появлении картинки

    private void Start()
    {
        if (targetObject == null)
        {
            targetObject = gameObject;
        }

        // Изначально выключаем объект
        if (targetObject != null)
        {
            targetObject.SetActive(false);
        }

        // Запускаем цикл появлений
        StartCoroutine(AppearRoutine());
    }

    private IEnumerator AppearRoutine()
    {
        while (true) // Бесконечный цикл
        {
            // Случайная задержка перед следующим появлением (от 40 до 60 секунд)
            float randomDelay = Random.Range(minDelay, maxDelay);
            Debug.Log($"Следующее появление через {randomDelay} секунд");

            yield return new WaitForSeconds(randomDelay);

            // Проигрываем звук перед появлением
            if (appearSound != null)
            {
                appearSound.Play();
                Debug.Log("Звук появления проигран");
            }

            // Включаем объект
            if (targetObject != null)
            {
                targetObject.SetActive(true);
                Debug.Log($"Картинка появилась на {visibleDuration} секунд");
            }

            // Ждём 1 секунду (картинка видна)
            yield return new WaitForSeconds(visibleDuration);

            // Выключаем объект
            if (targetObject != null)
            {
                targetObject.SetActive(false);
                Debug.Log("Картинка скрыта");
            }
        }
    }
}