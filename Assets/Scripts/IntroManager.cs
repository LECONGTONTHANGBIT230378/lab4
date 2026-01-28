using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement; 
using UnityEngine.UI; 

public class IntroManager : MonoBehaviour
{
    public VideoPlayer introVideo;
    public string gameplaySceneName = "Scene_Gameplay"; // Tên chính xác của Scene tiếp theo
    public Button skipButton;

    void Start()
    {
        // 1. Đăng ký sự kiện: Khi video chạy hết thì gọi hàm OnVideoFinished
        if (introVideo != null)
        {
            introVideo.loopPointReached += OnVideoFinished;
            introVideo.Play();
        }

        // 2. Đăng ký sự kiện: Khi nhấn nút Skip thì gọi hàm SkipIntro
        if (skipButton != null)
        {
            skipButton.onClick.AddListener(SkipIntro);
        }
    }

    void SkipIntro()
    {
        Debug.Log("Người chơi nhấn SKIP!");
        LoadGameplay();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video kết thúc tự động.");
        LoadGameplay();
    }

    void LoadGameplay()
    {
        // Chuyển sang màn chơi chính
        SceneManager.LoadScene(gameplaySceneName);
    }
}