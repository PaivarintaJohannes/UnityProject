using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class PlayerGunController : MonoBehaviour
{
    [SerializeField] float _fireRate;
    [SerializeField] AudioClip _shootingSound;
    [SerializeField] PlayerCamera playerCamera;
    [SerializeField] private Light2D muzzleLight;
    [SerializeField] private Transform muzzleLight_transform;
    [SerializeField] private Transform flashlight;
    [SerializeField] private Transform _tip;
    [SerializeField] ProjectileController _projectile;

    float _nextFireTime;
    Vector2 _lookDirection;
    
    void Update()
    {
        if (Time.timeScale == 0f)
            return;

       SetLookDirection();
       RotateGun();
       MirrorGun();

        if (Input.GetButton("Fire1") && Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + 1f / _fireRate;
            Shoot();
        }
    }

    void RotateGun()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 lookDirection = (mousePosition - (Vector2)transform.position).normalized;

        float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        
    }
    void MirrorGun()
    {
        float angle = transform.eulerAngles.z;

        if (angle > 90f && angle < 270f)
        {
            transform.localScale = new Vector3(1, -1, 1);

          
            flashlight.localScale = new Vector3(1, -1, 1);
            flashlight.localRotation = Quaternion.Euler(0, 0, 90f);
            muzzleLight_transform.localScale = new Vector3(1, -1, 1);
            muzzleLight_transform.localRotation = Quaternion.Euler(0, 0, 90f);
        }
        else
        {
            transform.localScale = new Vector3(1, 1, 1);

            flashlight.localScale = new Vector3(1, 1, 1);
            flashlight.localRotation = Quaternion.Euler(0, 0, -90f);
            muzzleLight_transform.localScale = new Vector3(1, 1, 1);
            muzzleLight_transform.localRotation = Quaternion.Euler(0, 0, -90f);
        }
    }
    void Shoot()
    {
        playerCamera.Shake(0.1f, 1f);
        AudioManager.Instance.PlayAudio(_shootingSound, AudioManager.SoundType.SFX, 1.2f, false);
        StartCoroutine(MuzzleFlash());
        ProjectileController newProjectile = Instantiate(_projectile, _tip.position, Quaternion.identity);
        newProjectile.InitializeProjectile(_lookDirection);
    }
    IEnumerator MuzzleFlash()
    {
        muzzleLight.enabled = true;

        yield return new WaitForSeconds(0.05f);

        muzzleLight.enabled = false;
    }

    void SetLookDirection()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        _lookDirection = (mousePosition - (Vector2)transform.position).normalized;
    }
}
