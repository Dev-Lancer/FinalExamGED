using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    public BulletPool bulletPool;
    public Transform firePoint;
    public float fireRate = 1.0f;
    private bool canShoot = true;
    private float fireTimer = 0.0f;
    private void Start()
    {
        fireTimer = fireRate;
    }
    private void Update()
    {
        fireTimer -= Time.deltaTime;
        if (Keyboard.current.spaceKey.isPressed && fireTimer <= 0f)
        {
            Debug.Log("Space key pressed. Shooting bullet.");
            GameObject bullet = bulletPool.GetBullet();
            bullet.transform.position = firePoint.position;
            bullet.transform.rotation = firePoint.rotation;
            bullet.SetActive(true);
            fireTimer = fireRate;
        }
    }
}
