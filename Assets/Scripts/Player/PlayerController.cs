using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Keyboard")]
    [SerializeField] float speed = 8f;
    [SerializeField] Key left = Key.A;
    [SerializeField] Key right = Key.D;

    [Header("Mouse / Touch")]
    [SerializeField] float pointerSpeed = 20f;   // how fast the Bin chases the pointer
    [SerializeField] bool requirePress = true;   // false = Bin follows the mouse without clicking

    [Header("Bounds")]
    [SerializeField] float edgePadding = 0.5f;   // half the catcher's width

    Camera cam;
    float minX, maxX;

    void Start()
    {
        cam = Camera.main;
        float halfWidth = cam.orthographicSize * cam.aspect;
        minX = cam.transform.position.x - halfWidth + edgePadding;
        maxX = cam.transform.position.x + halfWidth - edgePadding;
    }

    void Update()
    {
        Vector2 pos = transform.position;

        float dir = KeyboardDirection();
        if (dir != 0f)
        {
            pos.x += dir * speed * Time.deltaTime;
        }
        else if (TryGetPointerX(out float targetX))
        {
            pos.x = Mathf.MoveTowards(pos.x, targetX, pointerSpeed * Time.deltaTime);
        }

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }

    float KeyboardDirection()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return 0f;

        float dir = 0f;
        if (kb[left].isPressed)  dir -= 1f;
        if (kb[right].isPressed) dir += 1f;
        return dir;
    }

    bool TryGetPointerX(out float worldX)
    {
        worldX = 0f;
        Pointer pointer = Pointer.current;   // mouse, pen or touchscreen, whichever was used last
        if (pointer == null) return false;
        if (requirePress && !pointer.press.isPressed) return false;

        Vector2 screenPos = pointer.position.ReadValue();
        worldX = cam.ScreenToWorldPoint(screenPos).x;
        return true;
    }
}