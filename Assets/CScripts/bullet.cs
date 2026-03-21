using EZCameraShake;
using System.Collections;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class bullet : MonoBehaviour
{
    public Rigidbody2D rb;
    public float startScale = 0.0015f;
    public float endScale = 0.0068f;
    public float growTime = 0.5f;
    public GameObject ExplotionEffect;
    public AudioClip explosionSound;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        transform.localScale = Vector3.one * startScale;
        StartCoroutine(Grow());
        Destroy(this.gameObject, 5f);
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.up * 10f;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bomb"))
        {
            CameraShaker.Instance.ShakeOnce(4f, 4f, 0.1f, 0.3f);
            Instantiate(ExplotionEffect, transform.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(explosionSound, transform.position, 10f);
            Destroy(collision.gameObject);
            Destroy(this.gameObject);
        }
    }

    IEnumerator Grow()
    {
        float elapsed = 0f;

        while (elapsed < growTime)
        {
            float t = elapsed / growTime;
            transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = Vector3.one * endScale;
    }
}
