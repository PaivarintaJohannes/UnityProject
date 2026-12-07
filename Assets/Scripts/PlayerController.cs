using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D _rb;
    EntityHealth _entityHealth; // Lisätty viittaus EntityHealth-komponenttiin
    
    [SerializeField] Animator _animator;
    [SerializeField] SpriteRenderer _characterBody;
    [SerializeField] float movementSpeed;

    [SerializeField] AudioClip _footstep;
    [SerializeField] AudioClip _deathsound;
    [SerializeField] GameObject _gun;
    [SerializeField] Timer _timer;

    float _nextFootstepAudio = 0f;
    private bool _facingLeft = false;
    private bool isAlive = true;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _entityHealth = GetComponent<EntityHealth>();
        
    }

    void OnEnable()
    {
        if (_entityHealth != null)
        {
            _entityHealth.OnDeath += HandleDeath;
        }
    }

    void OnDisable()
    {
        if (_entityHealth != null)
        {
            _entityHealth.OnDeath -= HandleDeath;
        }
    }

    void Update()
    {
        HandlePlayerMovement();
    }

    private void HandlePlayerMovement()
    {
        if (!isAlive)
        {
            _rb.linearVelocity = Vector2.zero;
            _animator.SetBool("isWalking", false);
            return;
        }

        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector2 movement = new Vector2(moveHorizontal, moveVertical);
        movement = Vector2.ClampMagnitude(movement, 1f);
        _rb.linearVelocity = movement * movementSpeed;

        bool characterIsWalking = movement.magnitude > 0f;
        _animator.SetBool("isWalking", characterIsWalking);
        if (characterIsWalking)
        {
            handleWalkingSounds();
        }

        if (movement.x < 0f)
        {
            _facingLeft = true;
        }
        else if (movement.x > 0f)
        {
            _facingLeft = false;
        }

        _characterBody.flipX = _facingLeft;
    }

    // Tämä suoritetaan automaattisesti heti kun EntityHealth ilmoittaa kuolemasta
    private void HandleDeath()
    {
        if (!isAlive) return; // Estää kuoleman laukeamisen kahdesti

        isAlive = false;
        
        _rb.linearVelocity = Vector2.zero;
        _animator.SetBool("isWalking", false);
        _animator.SetBool("isDead", true);
        AudioManager.Instance.PlayAudio(_deathsound, AudioManager.SoundType.SFX, 1f, false);
        if (_timer != null)
        {
            _timer.StopTimer();
        }


        if (_gun != null)
        {
            Destroy(_gun);
        }
        GameManager.Instance.GameOver();
    }

    private void handleWalkingSounds()
    {
        if (Time.time >= _nextFootstepAudio && isAlive)
        {
            AudioManager.Instance.PlayAudio(_footstep, AudioManager.SoundType.SFX, 1f, false);
            float audioFrequency = _animator.GetCurrentAnimatorClipInfo(0)[0].clip.length / 1.5f;
            _nextFootstepAudio = Time.time + audioFrequency;
        }
    }
}
