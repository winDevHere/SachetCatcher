using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FallingItem : MonoBehaviour
{
    [SerializeField] float fallSpeed = 3;
    [SerializeField] int points = 1;
    float bottomY;

    void Start()
    {
        Camera cam = Camera.main;
        bottomY = cam.transform.position.y - cam.orthographicSize - 1;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.down * fallSpeed;
    }

    void Update()
    {
        if (transform.position.y < bottomY)
        {
            GameManager.Instance.LoseLife();    Debug.Log("Missed!");
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddScore(points);       Debug.Log("Caught! +" + points);
            Destroy(gameObject);
        }
    }

    public void SetFallSpeed(float value) => fallSpeed = value;
}