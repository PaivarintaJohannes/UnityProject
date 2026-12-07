using System;
using UnityEngine;


public class ProjectileController : MonoBehaviour
{

    [SerializeField] float _damage;
    [SerializeField] float _travelSpeed;
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] AudioClip _enemyHitSound;
    


    public void InitializeProjectile(Vector2 direction)
    {
        Launch(direction);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Enemy"))
        {
            DealDamage(collision.gameObject);
            Destroy(gameObject);
        }


    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Terrain"))
        {
            Destroy(gameObject);
        }
    }
    void DealDamage(GameObject target)
    {
        if (target.TryGetComponent(out EntityHealth entityHealth))
        {
            entityHealth.LoseHealth(_damage);
            AudioManager.Instance.PlayAudio(_enemyHitSound, AudioManager.SoundType.SFX, 1f, false);
        }
    }

    void Launch(Vector2 direction)
    {
        Vector2 movement = direction.normalized * _travelSpeed;
        _rb.linearVelocity = movement;
    }

}
