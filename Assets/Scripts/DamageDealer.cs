using System.Text;
using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    [SerializeField] float _dps;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        if (collision.gameObject.TryGetComponent(out EntityHealth entityHealth))
        {
            Debug.Log("damage dealt");
            entityHealth.LoseHealth(Time.fixedDeltaTime * _dps);
        }
    }

}
