using UnityEngine;

public class fallPhysics : MonoBehaviour
{
    private Rigidbody2D rb;
    public bool rotateOnFall = true;
    public bool forceXOnFall = true;
    public float rangeOfForceX = 0.1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (forceXOnFall)
            rb.AddForce(
                new Vector2(Random.Range(-rangeOfForceX, rangeOfForceX), 0f),
                ForceMode2D.Impulse
            );

        if (rotateOnFall)
            rb.AddTorque(Random.Range(-5f, 5f), ForceMode2D.Impulse);

    }

    void FixedUpdate()
    {
        rb.angularVelocity = Mathf.Clamp(rb.angularVelocity, -50f, 50f);
    }


}
