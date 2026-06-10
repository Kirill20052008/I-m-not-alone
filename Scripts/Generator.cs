using UnityEngine;
using UnityEngine.SceneManagement;

public class Generator : MonoBehaviour
{
    public GasCanister gasCanister;     // Канистра
    public AudioClip fillSound;         // Звук наливания бензина
    public AudioClip generatorSound;    // Звук заведённого генератора
    public AudioSource fillAudio;       // AudioSource для звука наливания
    public AudioSource generatorAudio;  // AudioSource для звука генератора
    public Animator generatorAnimator;  // Animator для анимации генератора

    [Header("Дополнительный объект")]
    public GameObject objectToEnable;   // Объект, который нужно включить через 25 секунд
    public AudioSource extraAudio;      // AudioSource для дополнительного звука

    [Header("Объект для выключения (ворота)")]
    public GameObject objectToDisable;  // Объект, который нужно выключить через 30 секунд
    public AudioSource disableSound;    // Звук при выключении объекта
    public AudioSource gateOpenSound;   // Звук после открытия ворот (через 31 секунду)

    [Header("Затемнение и переход в меню")]
    public GameObject fadePanel;        // Панель затемнения (UI Image)
    public AudioSource fadeSound;       // Звук перед затемнением

    private bool isRunning = false;

    void OnMouseDown()
    {
        if (isRunning)
        {
            Debug.Log("Генератор уже заведён!");
            return;
        }

        if (gasCanister == null)
        {
            gasCanister = FindObjectOfType<GasCanister>();
        }

        if (gasCanister == null || !gasCanister.IsHeld())
        {
            Debug.Log("Игрок подошёл к генератору без канистры — ничего не происходит.");
            return;
        }

        Debug.Log("Игрок нажал на генератор с канистрой! Заправляем...");

        // 1. Запускаем звук наливания бензина
        if (fillAudio != null)
        {
            fillAudio.Play();
        }

        // 2. Удаляем канистру через 2 секунды
        Invoke("RemoveCanister", 2f);

        // 3. Запускаем звук генератора через 20 секунд
        Invoke("StartGenerator", 20f);

        // 4. Включаем объект и проигрываем звук через 25 секунд
        Invoke("EnableObjectAndPlaySound", 25f);

        // 5. Выключаем объект (ворота) через 30 секунд
        Invoke("DisableObjectAndPlaySound", 30f);

        // 6. Звук после открытия ворот через 31 секунду
        Invoke("PlayGateOpenSound", 31f);

        // 7. Затемнение, звук и переход в меню через 60 секунд
        Invoke("StartFadeAndLoadMenu", 60f);
    }

    void RemoveCanister()
    {
        if (gasCanister != null)
        {
            Debug.Log("Канистра удаляется!");
            Destroy(gasCanister.gameObject);
        }
    }

    void StartGenerator()
    {
        if (generatorAudio != null)
        {
            generatorAudio.Play();
        }

        if (generatorAnimator != null)
        {
            generatorAnimator.Play("GeneratorRunning");
        }

        isRunning = true;
        Debug.Log("Генератор заведён через 20 секунд!");
    }

    void EnableObjectAndPlaySound()
    {
        // Включаем объект
        if (objectToEnable != null)
        {
            objectToEnable.SetActive(true);
            Debug.Log($"Объект {objectToEnable.name} включен через 25 секунд!");
        }
        else
        {
            Debug.LogWarning("objectToEnable не назначен в инспекторе!");
        }

        // Проигрываем звук
        if (extraAudio != null)
        {
            extraAudio.Play();
            Debug.Log("Дополнительный звук проигран через 25 секунд!");
        }
        else
        {
            Debug.LogWarning("extraAudio не назначен в инспекторе!");
        }
    }

    void DisableObjectAndPlaySound()
    {
        // Выключаем объект (ворота)
        if (objectToDisable != null)
        {
            objectToDisable.SetActive(false);
            Debug.Log($"Объект {objectToDisable.name} выключен через 30 секунд!");
        }
        else
        {
            Debug.LogWarning("objectToDisable не назначен в инспекторе!");
        }

        // Проигрываем звук выключения
        if (disableSound != null)
        {
            disableSound.Play();
            Debug.Log("Звук выключения проигран через 30 секунд!");
        }
        else
        {
            Debug.LogWarning("disableSound не назначен в инспекторе!");
        }
    }

    void PlayGateOpenSound()
    {
        // Проигрываем звук после открытия ворот
        if (gateOpenSound != null)
        {
            gateOpenSound.Play();
            Debug.Log("Звук после открытия ворот проигран через 31 секунду!");
        }
        else
        {
            Debug.LogWarning("gateOpenSound не назначен в инспекторе!");
        }
    }

    void StartFadeAndLoadMenu()
    {
        Debug.Log("Начинаем затемнение и переход в главное меню через 60 секунд!");

        // Проигрываем звук перед затемнением
        if (fadeSound != null)
        {
            fadeSound.Play();
        }

        // Включаем панель затемнения
        if (fadePanel != null)
        {
            fadePanel.SetActive(true);
            Debug.Log("Панель затемнения включена!");
        }
        else
        {
            Debug.LogWarning("fadePanel не назначен! Переход без затемнения.");
        }

        // Ждём 1 секунду и загружаем меню (сцена с индексом 0)
        Invoke("LoadMainMenu", 1f);
    }

    void LoadMainMenu()
    {
        Debug.Log("Загрузка главного меню (сцена с индексом 0)");
        SceneManager.LoadScene(0);
    }
}