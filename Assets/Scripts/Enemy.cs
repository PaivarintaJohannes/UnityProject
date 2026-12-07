using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] AudioClip _deathsound;
    [SerializeField] NavMeshAgent _agent;
    GameObject _target;
    EntityHealth _entityHealth; 
    [SerializeField] SpriteRenderer _characterBody;
    private bool _facingLeft = false;
    public void DestroyEnemy()
    {
        AudioManager.Instance.PlayAudio(_deathsound, AudioManager.SoundType.SFX, 1.0f, false);
        Destroy(gameObject);
    }

    void Awake()
    {
        _entityHealth = GetComponent<EntityHealth>();
        _agent = GetComponent<NavMeshAgent>();
        _agent.updateRotation = false;
    }
    void Start()
    {
        _target = GameObject.FindGameObjectWithTag("Player");
        _entityHealth.OnDeath += DestroyEnemy;
    }

    private void Update()
    {
        _agent.SetDestination(_target.transform.position);

        if (_agent.velocity.x < -0.01f)
        {
            _facingLeft = true;
        }
        else if (_agent.velocity.x > 0.01f)
        {
            _facingLeft = false;
        }

        _characterBody.flipX = _facingLeft;
    }
    void OnDisable()
    {
        _entityHealth.OnDeath += DestroyEnemy;
    }
}
