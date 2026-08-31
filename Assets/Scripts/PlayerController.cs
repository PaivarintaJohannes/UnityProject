using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D _rb;
    [SerializeField] Animator _animator;
    [SerializeField] SpriteRenderer _characterBody;
    [SerializeField] float movementSpeed;
    [SerializeField] int playerHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private bool isAlive = true;
    void Start()
    {
        _rb = gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

            HandlePlayerMovement();
            checkHitpoints();
     
    }

    private void HandlePlayerMovement()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector2 movement = new Vector2(moveHorizontal, moveVertical);
        movement = Vector2.ClampMagnitude(movement, 1f);
        _rb.linearVelocity = movement * movementSpeed;

        bool characterIsWalking = movement.magnitude > 0f;
        _animator.SetBool("isWalking", characterIsWalking);
        if (isAlive)
        {
            bool flipSprite = movement.x < 0f;
            _characterBody.flipX = flipSprite;
        }
        if (isAlive == false)
        {
            movementSpeed = 0f;

        }
    }
    private void checkHitpoints()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            playerHealth--;
        }
        if (playerHealth < 1)
        {
            isAlive = false;
            _animator.SetBool("isDead", true);
            
        }

    }
}
