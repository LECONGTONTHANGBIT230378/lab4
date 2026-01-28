using UnityEngine;
using UnityEngine.InputSystem; // Cần thiết cho Unity 6

public class GlobalAudioControl : MonoBehaviour
{
    private bool isMuted = false;
    private bool isPaused = false;

    void Update()
    {
        // 1. Xử lý Mute/Unmute bằng phím M
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            isMuted = !isMuted;
            // Thay đổi volume toàn cục (0 là tắt, 1 là bật)
            AudioListener.volume = isMuted ? 0f : 1f;
            Debug.Log(isMuted ? "Đã Mute âm thanh" : "Đã Unmute âm thanh");
        }

        // 2. Xử lý Pause/Resume bằng phím P
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            isPaused = !isPaused;
            // Tạm dừng/Tiếp tục toàn bộ âm thanh
            AudioListener.pause = isPaused;
            Debug.Log(isPaused ? "Đã Pause âm thanh" : "Đã Resume âm thanh");
        }
    }
}