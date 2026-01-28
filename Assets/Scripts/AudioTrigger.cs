using UnityEngine;

public class AudioTrigger : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        // Lấy component AudioSource gắn trên cùng GameObject
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Nhấn Space để Play
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
                Debug.Log("Playing Audio...");
            }
        }

        // Nhấn S để Stop
        if (Input.GetKeyDown(KeyCode.S))
        {
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
                Debug.Log("Stopped Audio.");
            }
        }
    }
}