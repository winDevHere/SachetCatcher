using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 5;
    [SerializeField] Key left = Key.A;
    [SerializeField] Key right = Key.D;
    float halfWidth;
    
    void Start()
    {
        Camera cam = Camera.main;
        halfWidth = cam.orthographicSize * cam.aspect;
    }

    void Update()
    {
        float dir = 0;
        var kb = Keyboard.current;
        
        if (kb == null) return;
        if (kb[left].isPressed)  dir = -1;
        if (kb[right].isPressed) dir = 1;
        
        Vector2 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + dir * speed * Time.deltaTime, -halfWidth, halfWidth) ;
        transform.position = pos;
    }
}
