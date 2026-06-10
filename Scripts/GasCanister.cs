using UnityEngine;

public class GasCanister : MonoBehaviour
{
    public string itemName = "Канистра с бензином";
    private bool isHeld = false;

    void OnMouseDown()
    {
        if (!isHeld)
        {
            isHeld = true;
            Debug.Log("Игрок взял: " + itemName);

            // Найти игрока
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                // Прикрепить канистру к игроку
                transform.SetParent(player.transform);
                // Позиция "в руке" (пример)
                transform.localPosition = new Vector3(0.5f, -0.5f, 1f);
                transform.localRotation = Quaternion.identity;
            }
        }
    }

    public bool IsHeld()
    {
        return isHeld;
    }
}