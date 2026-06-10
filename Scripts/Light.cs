using UnityEngine;

public class light : MonoBehaviour
{
    public GameObject light1;  // Или Light light1;
    private bool isLightOn = false;
    public AudioSource Soundlight;
    void Update()
    {
        // Клик ЛКМ = toggle вкл/выкл
        if (Input.GetMouseButtonDown(0))
        {
            Light();
        }
    }

    public void Light()
    {
        isLightOn = !isLightOn;
        light1.SetActive(isLightOn);
        Soundlight.Play();
    }
}
