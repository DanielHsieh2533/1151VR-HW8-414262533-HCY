using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private GameObject player;

    void Update()
    {
        if (player == null) return;

        Vector3 playerPos = player.transform.position;
        transform.position = new Vector3(
            transform.position.x,
            playerPos.y,
            transform.position.z
        );
    }
}
