using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement; // Dùng nếu bạn muốn chuyển Scene

public class VideoEventManager : MonoBehaviour
{
    private VideoPlayer videoPlayer;
    public GameObject endUI; // Kéo Canvas/Panel kết thúc vào đây

    void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();

        // 1. Đăng ký sự kiện khi video đã chuẩn bị xong (load xong)
        videoPlayer.prepareCompleted += OnVideoPrepared;

        // 2. Đăng ký sự kiện khi video chạy hết
        videoPlayer.loopPointReached += OnVideoFinished;

        // Bắt đầu chuẩn bị video
        videoPlayer.Prepare();
    }

    void OnVideoPrepared(VideoPlayer source)
    {
        Debug.Log("Video đã load xong và sẵn sàng phát!");
        // Bạn có thể cho phép phát video ở đây
        source.Play();
    }

    void OnVideoFinished(VideoPlayer source)
    {
        Debug.Log("Video đã chạy hết rồi!");
        
        // Hiển thị UI kết thúc
        if (endUI != null)
        {
            endUI.SetActive(true);
        }

        // Hoặc nếu bạn muốn chuyển Scene, hãy dùng dòng sau:
        // SceneManager.LoadScene("Tên_Scene_Gameplay");
    }
}