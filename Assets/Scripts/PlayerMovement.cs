using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float forwardSpeed = 9f;
    public float maxSpeed = 16f;
    public float acceleration = 0.15f;
    public float sideSpeed = 8f;
    public float roadLimit = 3.2f;
    public Transform[] limbs;   // lengan dan kaki untuk animasi lari

    CharacterController controller;
    float verticalSpeed;

    void Awake() { controller = GetComponent<CharacterController>(); }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        forwardSpeed = Mathf.Min(maxSpeed, forwardSpeed + acceleration * Time.deltaTime);
        verticalSpeed = controller.isGrounded ? -2f : verticalSpeed - 20f * Time.deltaTime;

        float x = transform.position.x;
        float nextX = Mathf.Clamp(x + ReadInput() * sideSpeed * Time.deltaTime, -roadLimit, roadLimit);

        Vector3 motion = new Vector3(nextX - x, verticalSpeed * Time.deltaTime, forwardSpeed * Time.deltaTime);
        controller.Move(motion);

        float swing = Mathf.Sin(Time.time * 12f) * 40f;
        for (int i = 0; i < limbs.Length; i++)
            limbs[i].localRotation = Quaternion.Euler((i == 0 || i == 3) ? swing : -swing, 0f, 0f);
    }

    float ReadInput()
    {
        float h = 0f;
#if ENABLE_INPUT_SYSTEM
        Keyboard k = Keyboard.current;
        if (k == null) return 0f;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) h -= 1f;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) h += 1f;
#else
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) h -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h += 1f;
#endif
        return h;
    }
}
