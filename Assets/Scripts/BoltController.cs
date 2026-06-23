using UnityEngine;

public class BoltController : MonoBehaviour
{
    public float forwardSpeed = 8f;
    public float jumpForce = 5f;
    public float rotationSpeed = 5f;

    private Rigidbody rb;
    private AudioSource audioSource;

    public AudioClip jumpSound;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {
        if (GameManager.Instance.isDead)
            return;

        // 🚀 движение ВПЕРЁД через физику
        rb.linearVelocity = new Vector3(
            0,
            rb.linearVelocity.y,
            forwardSpeed
        );
    }

    void Update()
    {
        if (GameManager.Instance.isDead)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector3(
                0,
                0,
                rb.linearVelocity.z
            );

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            audioSource.PlayOneShot(jumpSound);
        }

        // 🔄 вращение
        float tilt = rb.linearVelocity.y * 5f;

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            Quaternion.Euler(tilt, 0, -tilt),
            rotationSpeed * Time.deltaTime
        );
    }

    private void OnCollisionEnter(Collision collision)
    {
        GameManager.Instance.GameOver();
    }
}