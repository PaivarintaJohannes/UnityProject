using UnityEngine;
using System.Collections;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] Transform _player;

    public float cameraSpeed = 5f;

    private Vector3 shakeOffset;

    void Update()
    {
        Vector3 targetPosition = new Vector3(
            _player.position.x,
            _player.position.y,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition + shakeOffset,
            cameraSpeed * Time.deltaTime
        );
    }

    public void Shake(float duration = 0.08f, float strength = 0.15f)
    {
        StartCoroutine(ShakeCoroutine(duration, strength));
    }

    private IEnumerator ShakeCoroutine(float duration, float strength)
    {
        float timer = 0f;

        while (timer < duration)
        {
            shakeOffset = new Vector3(
                Random.Range(-strength, strength),
                Random.Range(-strength, strength),
                0f
            );

            timer += Time.deltaTime;
            yield return null;
        }

        shakeOffset = Vector3.zero;
    }
}