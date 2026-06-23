using UnityEngine;

public class PipeDestroyer : MonoBehaviour
{
    public Transform player;

    void Update()
    {
        if (
            transform.position.z <
            player.position.z - 20
        )
        {
            Destroy(gameObject);
        }
    }
}