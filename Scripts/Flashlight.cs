using UnityEngine;

public class Flashlight : MonoBehaviour
{
    [Header("Настройки фонарика")]
    public Light flashlightLight;    // Источник света
    public AudioSource clickSound;   // Звук клика
    public KeyCode toggleKey = KeyCode.Mouse1;  // Правая кнопка мыши

    private bool isOn = false;

    void Start()
    {
        if (flashlightLight == null)
            flashlightLight = GetComponent<Light>();

        if (flashlightLight != null)
            flashlightLight.enabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleFlashlight();
        }
    }

    void ToggleFlashlight()
    {
        isOn = !isOn;

        if (flashlightLight != null)
            flashlightLight.enabled = isOn;

        if (clickSound != null)
            clickSound.Play();

        Debug.Log($"Фонарик {(isOn ? "включен" : "выключен")}");
    }
}