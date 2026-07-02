using UnityEngine;

public class TestPlayerMovement : MonoBehaviour
{
    private Rigidbody PlayerRb;

    [Header("Player Settings")]
    public float PlayerSpeed = 8f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerRb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveX, 0f, moveZ).normalized;

        PlayerRb.linearVelocity = new Vector3(movement.x * PlayerSpeed, PlayerRb.linearVelocity.y, movement.z * PlayerSpeed);
    }
}