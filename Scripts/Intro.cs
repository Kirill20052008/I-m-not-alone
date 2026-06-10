using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class StartButtonIntro : MonoBehaviour
{
    [Header("UI")]
    public GameObject blackPanel;
    public Animator panelAnimator;
    public Animator AnimEnterText;
    public TextMeshProUGUI dialogueText;
    public GameObject EnterText;

    [Header("Dialogue")]
    public string[] heroLines = {
        "Я остался один дома, но, ничего страшного, не в первый раз так.",
        "Я вообще люблю оставаться один дома, никто тебе не мешает, ни о чём не просит",
        "Единственное у нас район не очень, много алкашей и других дебоширов...?.."
    };

    [Header("Звуки")]
    public AudioSource BackGroundSound;
    public AudioSource AxeSound;
    public AudioSource AxeEnterSound;
    public AudioSource BackSDialog;
    public AudioSource EnterSound;
    public AudioSource FlicerSound;
    public AudioSource LightOnSound;

    public float fadeDuration = 1.5f;

    private int currentLineIndex = 0;
    private bool waitingForEnter = false;
    private bool introStarted = false;

    public int countEnter = 0;

    public void OnStartButton()
    {
        if (introStarted) return;

        introStarted = true;

        // Затухание звуков
        StartCoroutine(FadeAudio(BackGroundSound, fadeDuration));
        StartCoroutine(FadeAudio(AxeSound, fadeDuration));
        StartCoroutine(FadeAudio(AxeEnterSound, fadeDuration));
        StartCoroutine(FadeAudio(FlicerSound, fadeDuration));

        blackPanel.SetActive(true);
        panelAnimator.SetTrigger("Fade");
        StartCoroutine(WaitAfterFade());
        BackSDialog.Play();
        LightOnSound.Play();

        EnterText.SetActive(true);
    }

    private IEnumerator WaitAfterFade()
    {
        yield return new WaitForSeconds(6f);

        // Первый текст + фон диалога (БЕЗ EnterSound)
        ShowNextLine();
        waitingForEnter = true;
    }

    private IEnumerator FadeAudio(AudioSource source, float fadeTime)
    {
        float startVolume = source.volume;

        while (source.volume > 0)
        {
            source.volume -= startVolume * Time.deltaTime / fadeTime;
            yield return null;
        }

        source.volume = 0;
        source.Stop();
    }

    private void ShowNextLine()
    {
        // EnterSound ТОЛЬКО для переходов между текстами (НЕ для первого)
        if (currentLineIndex > 0)  // Первый текст = index 0, звук с index 1+
        {
            if (countEnter == 0)
            {
                AnimEnterText.SetTrigger("Out");
            }
            EnterSound.Play();
            countEnter += 1;
        }

        // Проверяем, есть ли ещё строки
        if (currentLineIndex >= heroLines.Length)
        {
            // Это последняя строка, запускаем переход на сцену 1 через 3 секунды
            StartCoroutine(LoadNextSceneAfterDelay(3f));
            return;
        }

        dialogueText.gameObject.SetActive(true);
        dialogueText.text = heroLines[currentLineIndex];
        currentLineIndex++;
    }

    private void EndIntro()
    {
        waitingForEnter = false;
        dialogueText.gameObject.SetActive(false);
        panelAnimator.SetTrigger("FadeOut");
    }

    private IEnumerator LoadNextSceneAfterDelay(float delay)
    {
        waitingForEnter = false;
        dialogueText.gameObject.SetActive(false);

        Debug.Log($"Текст закончился! Загрузка сцены с индексом 1 через {delay} секунд...");

        yield return new WaitForSeconds(delay);

        Debug.Log("Загрузка сцены с индексом 1");
        SceneManager.LoadScene(1);
    }

    void Update()
    {
        if (waitingForEnter && Input.GetKeyDown(KeyCode.Return))
        {
            dialogueText.text = "";
            ShowNextLine();
        }
    }
}