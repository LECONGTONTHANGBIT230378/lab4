using UnityEngine;
using UnityEngine.Video;
using UnityEngine.InputSystem; // Thư viện bắt buộc cho Unity 6

public class Lab5Controller : MonoBehaviour
{
    private VideoPlayer videoPlayer;

    void Start()
    {
        // Tự động lấy component Video Player gắn trên cùng object
        videoPlayer = GetComponent<VideoPlayer>();
    }

    void Update()
    {
        // Kiểm tra nếu phím V được nhấn xuống trong frame này
        if (Keyboard.current.vKey.wasPressedThisFrame)
        {
            if (videoPlayer != null)
            {
                videoPlayer.Play();
                Debug.Log("Đang phát video Lab 5...");
            }
        }
    }
}