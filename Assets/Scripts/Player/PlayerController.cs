using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 8f;
    [SerializeField] Key left = Key.A;
    [SerializeField] Key right = Key.D;
    [SerializeField] float edgePadding = 0.5f; // half the catcher's width

    float minX, maxX;
    
    void Start()
    {
        Camera cam = Camera.main;
        float halfWidth = cam.orthographicSize * cam.aspect;
        minX = cam.transform.position.x - halfWidth + edgePadding;
        maxX = cam.transform.position.x + halfWidth - edgePadding;
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;
        
        float dir = 0f;
        if (kb[left].isPressed)  dir -= 1f;
        if (kb[right].isPressed) dir += 1f;
        
        Vector2 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + dir * speed * Time.deltaTime, minX, maxX) ;
        transform.position = pos;
    }
}
