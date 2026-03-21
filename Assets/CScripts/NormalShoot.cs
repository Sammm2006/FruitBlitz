using UnityEngine;

public class NormalShoot : MonoBehaviour
{
    private GameObject bullet;
    private AudioClip shootSound;
    private Transform bulletSpawn;

    public PlayerMovement playerMovement;

    void Start()
    {
        playerMovement = GameObject.Find("Player").GetComponent<PlayerMovement>();
        bullet = playerMovement.bulletPrefab;
        shootSound = playerMovement.shootSound;
        bulletSpawn = playerMovement.bulletSpawn.transform;
    }

    public void Shoot()
    {
        if (playerMovement.bulletCount > 0)
        {
            Instantiate(bullet, bulletSpawn.position, bulletSpawn.rotation);
            AudioSource.PlayClipAtPoint(shootSound, Camera.main.transform.position); 
            playerMovement.bulletCount--;
        }
    }
}
