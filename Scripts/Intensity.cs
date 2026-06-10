using UnityEngine;
using UnityEngine.Rendering.PostProcessing;  // Для Built-in RP
using System.Collections;

public class RandomBloomIntensity : MonoBehaviour
{
    [Header("Настройки Bloom")]
    public float minIntensity = 0.5f;
    public float maxIntensity = 3f;
    public float changeInterval = 0.2f;

    private PostProcessVolume volume;
    private Bloom bloomEffect;

    void Start()
    {
        volume = GetComponent<PostProcessVolume>();

        if (volume.profile.TryGetSettings(out bloomEffect))
        {
            Debug.Log("✅ Bloom найден! Запускаем рандомайзер");
            StartCoroutine(RandomizeBloom());
        }
        else
        {
            Debug.LogError("❌ Bloom не найден в профиле! Добавь его в PostProcess Profile");
        }
    }

    IEnumerator RandomizeBloom()
    {
        while (true)
        {
            float randomIntensity = Random.Range(minIntensity, maxIntensity);
            bloomEffect.intensity.value = randomIntensity;

            yield return new WaitForSeconds(changeInterval);
        }
    }
}
