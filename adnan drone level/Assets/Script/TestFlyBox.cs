using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class TestFlyBox : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float verticalSpeed = 6f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        float moveX = 0f;
        float moveZ = 0f;
        float moveY = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            moveX -= 1f;
        }
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            moveX += 1f;
        }
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
        {
            moveZ += 1f;
        }
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
        {
            moveZ -= 1f;
        }
        if (Keyboard.current.eKey.isPressed)
        {
            moveY += 1f;
        }
        if (Keyboard.current.qKey.isPressed)
        {
            moveY -= 1f;
        }

        Vector3 movement = new Vector3(moveX * moveSpeed, moveY * verticalSpeed, moveZ * moveSpeed);
        transform.Translate(movement * Time.deltaTime, Space.World);
    }
}