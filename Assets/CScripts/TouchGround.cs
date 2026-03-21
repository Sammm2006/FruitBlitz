using UnityEngine;

public class TouchGround : MonoBehaviour
{
    public ParticleSystem groundTouchEffect;
    public AudioClip groundTouchSound;
    public float soundVolume = 1.0f;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            Instantiate(groundTouchEffect, transform.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(groundTouchSound, transform.position, soundVolume);
            Destroy(gameObject);
        }
    }
}
