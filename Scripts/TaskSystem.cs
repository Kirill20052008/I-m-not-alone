using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class TaskSystem : MonoBehaviour
{
    [Header("Настройки загадки для ЭТОГО объекта")]
    public string riddleQuestion = "Chto mozhno uvidet s zakrytymi glazami?";
    public Sprite riddleImage;              // Картинка загадки
    public string[] answers = { "Son", "Tmu", "Svet" };
    public int correctAnswer = 0;           // 0, 1 или 2
    public int riddleID = 1;                // ID загадки (1, 2 или 3)

    [Header("UI Панели")]
    public GameObject taskPanel;            // Панель с заданием
    public Image riddleUIImage;             // Картинка в UI
    public TextMeshProUGUI riddleText;      // Текст загадки
    public TextMeshProUGUI[] answerTexts;   // Тексты ответов (3 штуки)

    [Header("Звуки")]
    public AudioSource interactSound;       // Звук при нажатии на объект 🔘
    public AudioSource correctSound;        // Звук правильного ответа ✅
    public AudioSource scareSound;          // Звук скримера
    public AudioSource teleportSound;       // Звук после телепортации 🚀

    [Header("Скример")]
    public GameObject scarePanel;           // Панель скримера

    [Header("Телепортация (для загадки с философом)")]
    public Transform teleportPoint;         // Точка телепортации
    public GameObject objectToDisable;      // Объект, который нужно отключить после телепортации

    // Статические переменные для хранения прогресса
    private static bool riddle1Completed = false;
    private static bool riddle2Completed = false;
    private static bool riddle3Completed = false;

    private bool isTaskActive = false;
    private bool waitingForAnswer = false;
    private bool isActive = true;

    void Start()
    {
        if (taskPanel != null)
            taskPanel.SetActive(false);

        if (scarePanel != null)
            scarePanel.SetActive(false);

        UpdateRiddleStatus();
    }

    void UpdateRiddleStatus()
    {
        switch (riddleID)
        {
            case 1:
                isActive = !riddle1Completed;
                break;
            case 2:
                isActive = !riddle2Completed;
                break;
            case 3:
                isActive = (riddle1Completed && riddle2Completed) && !riddle3Completed;
                break;
        }

        if (gameObject != null)
        {
            gameObject.SetActive(isActive);
            Debug.Log($"Zagadka {riddleID}: Aktivna = {isActive}");
        }
    }

    void Update()
    {
        if (waitingForAnswer)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
                OnAnswerSelected(0);
            else if (Input.GetKeyDown(KeyCode.Alpha2))
                OnAnswerSelected(1);
            else if (Input.GetKeyDown(KeyCode.Alpha3))
                OnAnswerSelected(2);
        }
    }

    void OnMouseDown()
    {
        if (gameObject.CompareTag("Task1") && !isTaskActive && isActive)
        {
            if (interactSound != null)
                interactSound.Play();

            OpenTaskPanel();
        }
    }

    void OpenTaskPanel()
    {
        isTaskActive = true;
        waitingForAnswer = true;

        if (taskPanel != null)
            taskPanel.SetActive(true);

        if (riddleUIImage != null && riddleImage != null)
        {
            riddleUIImage.sprite = riddleImage;
            riddleUIImage.gameObject.SetActive(true);
        }

        if (riddleText != null)
            riddleText.text = riddleQuestion;

        for (int i = 0; i < answerTexts.Length && i < answers.Length; i++)
        {
            if (answerTexts[i] != null)
                answerTexts[i].text = $"{i + 1}. {answers[i]}";
        }
    }

    void OnAnswerSelected(int answerIndex)
    {
        if (!waitingForAnswer) return;
        waitingForAnswer = false;

        if (answerIndex == correctAnswer)
        {
            StartCoroutine(CorrectAnswer());
        }
        else
        {
            StartCoroutine(WrongAnswer());
        }
    }

    IEnumerator CorrectAnswer()
    {
        Debug.Log($"Pravilno! Zagadka {riddleID} razgadana!");

        if (correctSound != null)
            correctSound.Play();

        // Отмечаем загадку как разгаданную
        switch (riddleID)
        {
            case 1:
                riddle1Completed = true;
                break;
            case 2:
                riddle2Completed = true;
                break;
            case 3:
                riddle3Completed = true;
                break;
        }

        yield return new WaitForSeconds(0.2f);

        if (taskPanel != null)
            taskPanel.SetActive(false);

        isTaskActive = false;

        // Если это загадка с философом (ID 3) - телепортируем
        if (riddleID == 3)
        {
            StartCoroutine(TeleportAfterDelay());
        }
        else
        {
            // Обновляем статус всех загадок
            UpdateAllRiddles();
        }
    }

    IEnumerator TeleportAfterDelay()
    {
        Debug.Log("Zagadka filosofa razgadana! Teleportatsiya...");

        yield return new WaitForSeconds(0.5f);

        // Телепортируем игрока
        if (teleportPoint != null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.position = teleportPoint.position;
                Debug.Log($"Igrok teleportirovan v {teleportPoint.position}");

                // Звук после телепортации
                if (teleportSound != null)
                {
                    teleportSound.Play();
                    Debug.Log("Zvuk teleportacii proigran!");
                }
            }
            else
            {
                Debug.LogWarning("Player ne nayden! Postavte tag 'Player' na obekt igroka");
            }
        }
        else
        {
            Debug.LogWarning("TeleportPoint ne naznachen v inspektore!");
        }

        // Отключаем объект в инспекторе
        if (objectToDisable != null)
        {
            objectToDisable.SetActive(false);
            Debug.Log($"Objekt {objectToDisable.name} otklyuchen");
        }

        // Обновляем статус загадок
        UpdateAllRiddles();
    }

    void UpdateAllRiddles()
    {
        TaskSystem[] allRiddles = FindObjectsOfType<TaskSystem>(true);
        Debug.Log($"Naydeno obektov s zagadkami: {allRiddles.Length}");

        foreach (TaskSystem riddle in allRiddles)
        {
            riddle.UpdateRiddleStatus();
        }
    }

    IEnumerator WrongAnswer()
    {
        Debug.Log("Nepravilno! Skrimer...");

        if (taskPanel != null)
            taskPanel.SetActive(false);

        yield return new WaitForSeconds(0.3f);

        if (scareSound != null)
            scareSound.Play();

        if (scarePanel != null)
            scarePanel.SetActive(true);

        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene(1);
    }
}