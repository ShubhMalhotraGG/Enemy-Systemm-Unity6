using JetBrains.Annotations;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player Health Settings")]
    public int MaxPlayerHealth = 6;
    public int CurrentPlayerHealth;

    [Header("Player's Important Refferences")]
    public GameObject PlayerHead;
    public TestPlayerMovement PlayerMovementScript;

    private void Start()
    {
        CurrentPlayerHealth = MaxPlayerHealth; // Sets Current Player Health to Max Player health at start of the game

        PlayerMovementScript = GetComponent<TestPlayerMovement>(); // Automatically adds the refference of movement script
    }

    private void Update()
    {
        if (CurrentPlayerHealth <= 0) // Performs death if the player health reaches 0 or below
        {
            PlayerDeath();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("EnemyBullet")) // if enemy's projectile bullet hits player then it will give damage of 1
        {
            CurrentPlayerHealth--;
        }
    }

    public void PlayerDeath()
    {
        PlayerMovementScript.enabled = false; // when player dies the movement is disabled
        Rigidbody PlayerHeadRigidbody = PlayerHead.GetComponent<Rigidbody>(); // A refference for the Head,s rigidbody in player gameobject
        PlayerHeadRigidbody.isKinematic = false; // the hovering sphere/head will automatically fall giving the efect of death of player
    }
}
