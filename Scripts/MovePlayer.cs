using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Настройки движения")]
    public float speed = 5f;

    [Header("Настройки камеры")]
    public float mouseSensitivity = 2f;
    public float clampAngle = 80f;

    [Header("Звуки")]
    public AudioSource WalkGroundSound;
    public AudioSource WalkRoadSound;
    public AudioSource WalkParkingSound;

    [Header("Анимация камеры")]
    public Animator cameraAnimator;

    private Rigidbody rb;
    private Camera mainCamera;
    private float xRotation = 0f;
    private bool isWalking = false;
    private string currentSurface = "Ground";
    private string previousSurface = "";

    private float raycastDistance = 1.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody не найден на объекте!");
            return;
        }

        mainCamera = Camera.main;

        if (cameraAnimator == null)
        {
            // Если не назначен, ищем Animator на камере
            cameraAnimator = mainCamera.GetComponent<Animator>();
            if (cameraAnimator == null)
            {
                Debug.LogError("Animator не найден на камере!");
            }
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        rb.freezeRotation = true;

        if (WalkGroundSound == null) Debug.LogError("Walk Ground Sound не назначен!");
        if (WalkRoadSound == null) Debug.LogError("Walk Road Sound не назначен!");
        if (WalkParkingSound == null) Debug.LogError("Walk Parking Sound не назначен!");
    }

    void Update()
    {
        // Определяем поверхность
        DetermineSurface();

        // Движение WASD
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        Vector3 move = (forward * vertical + right * horizontal).normalized;

        if (move.magnitude > 0.1f)
        {
            rb.velocity = new Vector3(move.x * speed, rb.velocity.y, move.z * speed);

            // Проверяем, нужно ли переключить звук
            if (currentSurface != previousSurface)
            {
                PlayWalkSound();
                previousSurface = currentSurface;
            }
            else if (!isWalking)
            {
                PlayWalkSound();
            }

            // Включаем анимацию ходьбы
            if (!isWalking)
            {
                cameraAnimator.SetTrigger("Walk");
                isWalking = true;
            }
        }
        else
        {
            rb.velocity = new Vector3(0, rb.velocity.y, 0);

            if (isWalking)
            {
                StopAllWalkSounds();

                // Включаем анимацию покоя
                cameraAnimator.SetTrigger("Idle");

                isWalking = false;
                previousSurface = "";
            }
        }

        // Вращение камеры мышью
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up, mouseX);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -clampAngle, clampAngle);
        mainCamera.transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
    }

    void DetermineSurface()
    {
        RaycastHit hit;
        Vector3 rayOrigin = transform.position;

        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, raycastDistance))
        {
            string tag = hit.collider.tag;

            if (tag == "Road")
            {
                currentSurface = "Road";
            }
            else if (tag == "Parking")
            {
                currentSurface = "Parking";
            }
            else
            {
                currentSurface = "Ground";
            }
        }
        else
        {
            currentSurface = "Ground";
        }
    }

    void PlayWalkSound()
    {
        StopAllWalkSounds();

        switch (currentSurface)
        {
            case "Road":
                if (WalkRoadSound != null)
                {
                    WalkRoadSound.Play();
                    Debug.Log("Звук Road.play");
                }
                break;
            case "Parking":
                if (WalkParkingSound != null)
                {
                    WalkParkingSound.Play();
                    Debug.Log("Звук Parking.play");
                }
                break;
            default:
                if (WalkGroundSound != null)
                {
                    WalkGroundSound.Play();
                    Debug.Log("Звук Ground.play");
                }
                break;
        }
    }

    void StopAllWalkSounds()
    {
        if (WalkGroundSound != null) WalkGroundSound.Stop();
        if (WalkRoadSound != null) WalkRoadSound.Stop();
        if (WalkParkingSound != null) WalkParkingSound.Stop();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, Vector3.down * raycastDistance);
    }
}