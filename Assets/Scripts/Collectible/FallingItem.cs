using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FallingItem : MonoBehaviour
{
    [SerializeField] float fallSpeed = 3;
    [SerializeField] int points = 1;
    [SerializeField] bool isBad;                  // catching it costs a life
    [SerializeField] float speedMultiplier = 1f;  // e.g. 1.3 = golden falls faster
    float bottomY;

    void Start()
    {
        Camera cam = Camera.main;
        bottomY = cam.transform.position.y - cam.orthographicSize - 1;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.down * fallSpeed * speedMultiplier;
    }

    void Update()
    {
        if (transform.position.y < bottomY)
        {
            if (!isBad) GameManager.Instance.LoseLife(); // missing a bad item is fine
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (isBad) GameManager.Instance.LoseLife();
            else GameManager.Instance.AddScore(points);
            Destroy(gameObject);
        }
    }

    public void SetFallSpeed(float value) => fallSpeed = value;
}