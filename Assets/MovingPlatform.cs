
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float speed;
    public int startingPoint;
    public Transform[] points;

    private int i;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        i = startingPoint;
        rb.position = points[startingPoint].position;
    }

    void FixedUpdate()
    {
        if (Vector2.Distance(rb.position, points[i].position) < 0.2f)
        {
            i++;

            if (i == points.Length)
            {
                i = 0;
            }
        }

        rb.MovePosition(Vector2.MoveTowards(
            rb.position,
            points[i].position,
            speed * Time.fixedDeltaTime
        ));
    }
}
