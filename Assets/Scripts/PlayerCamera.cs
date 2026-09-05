using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] Transform _player;

    public float cameraSpeed = 5f;

    void Update()
    {
        Vector3 targetPosition = new Vector3(
            _player.position.x,
            _player.position.y,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            cameraSpeed * Time.deltaTime
        );
    }
}
