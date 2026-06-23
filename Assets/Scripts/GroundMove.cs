using UnityEngine;

public class WorldMove : MonoBehaviour
{
    public float speed = 8f;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isDead)
            return;

        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}