using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    [SerializeField] float moveSpeed = 0.2f;
    [SerializeField] float steerSpeed = 0.2f;

    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        float changeSteer = 0f;

        if (Gamepad.current != null)
        {
            changeSteer = Gamepad.current.leftStick.x.ReadValue();
        }
        else if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                changeSteer = -1f;
            }
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                changeSteer = 1f;
            }
        }

        float changMove = 0f;
        if (Gamepad.current != null)        {
            changMove = Gamepad.current.leftStick.y.ReadValue();
        }
        else if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            {
                changMove = 1f;
            }
            else if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            {
                changMove = -1f;
            }
        }
        transform.Translate(0, changMove * moveSpeed * Time.deltaTime, 0);
        transform.Rotate(0, 0, -changeSteer* steerSpeed * Time.deltaTime);
    }
}
