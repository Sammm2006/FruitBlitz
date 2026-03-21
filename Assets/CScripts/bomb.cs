using UnityEngine;
using EZCameraShake;
using System.Collections;

public class bomb : MonoBehaviour
{
    private bool hasHit = false;
    public GameObject explosionEffect;
    public AudioClip explosionSound;
    public GameObject GroundBreakEffect;
    public GameObject RedFlash;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) return;

        if (collision.CompareTag("Ground"))
        {
            Instantiate(GroundBreakEffect, transform.position, Quaternion.identity);
            CameraShaker.Instance.ShakeOnce(2f, 2f, 0.1f, 0.2f);
            hasHit = true;
            AudioSource.PlayClipAtPoint(explosionSound, transform.position, 10f);
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }

        if (collision.CompareTag("Player"))
        {
            CameraShaker.Instance.ShakeOnce(2f, 2f, 0.1f, 0.2f);
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(explosionSound, transform.position, 10f);

            // Start the flash coroutine
            StartCoroutine(FlashRed());
        }
    }

    private IEnumerator FlashRed()
    {
        RedFlash.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        RedFlash.SetActive(false);
    }
}
