using UnityEngine;

public class FootstepSystem : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] footstepClips;
    public float stepInterval = 0.5f;
    public float volume = 0.7f;

    private Animator animator;
    private float timer;

    void Start()
    {
        animator = GetComponent<Animator>();
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        float speed = animator.GetFloat("Speed");
        if (speed > 0.1f)
        {
            timer += Time.deltaTime;
            if (timer >= stepInterval)
            {
                audioSource.PlayOneShot(footstepClips[Random.Range(0, footstepClips.Length)], volume);
                timer = 0f;
            }
        }
        else
        {
            timer = 0f;
        }
    }
}