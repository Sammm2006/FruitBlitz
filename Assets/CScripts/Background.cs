using UnityEngine;

public class Background : MonoBehaviour
{
    public Transform player;      // Reference to your player
    public float parallaxFactor = 0.2f; // How much slower background moves
    private Vector3 previousPlayerPos;

    void Start()
    {
        if (player == null)
            Debug.LogError("Assign player in ParallaxBackground script!");

        previousPlayerPos = player.position;
    }

    void LateUpdate()
    {
        Vector3 deltaMovement = player.position - previousPlayerPos;

        // Move background slower than player
        transform.position += new Vector3(deltaMovement.x * parallaxFactor, 0);

        previousPlayerPos = player.position;
    }
}
