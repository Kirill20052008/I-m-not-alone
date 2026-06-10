using UnityEngine;

public class ZoneTrigger : MonoBehaviour
{
    public GameObject character;      // Девушка (персонаж)
    public AudioSource firstAudio;    // AudioSource для звука 1
    public AudioSource secondAudio;   // AudioSource для звука 2
    public GasCanister gasCanister;   // Канистра
    public Vector3 teleportPosition;  // Точка телепортации

    private bool triggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (!other.CompareTag("Player"))
            return;

        if (gasCanister == null)
        {
            gasCanister = FindObjectOfType<GasCanister>();
        }

        if (gasCanister == null || !gasCanister.IsHeld())
        {
            Debug.Log("Игрок зашёл в зону без канистры — ничего не происходит.");
            return;
        }

        triggered = true;
        Debug.Log("Игрок с канистрой в зоне! Активируем девушку и звук.");

        // 1. Активируем девушку
        if (character != null)
        {
            character.SetActive(true);
        }

        // 2. Проигрываем звук 1
        if (firstAudio != null)
        {
            firstAudio.Play();
        }

        // 3. Проигрываем звук 2
        if (secondAudio != null)
        {
            secondAudio.Play();
        }

        // 4. Телепортация через 5 секунд
        Invoke("TeleportPlayer", 5f);
    }

    void TeleportPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Debug.Log("Телепортация игрока в точку: " + teleportPosition);
            player.transform.position = teleportPosition;
        }
    }
}