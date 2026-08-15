using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class IntroStartScreen : MonoBehaviour
{
    [Header("视频播放器")]
    public VideoPlayer videoPlayer;
    [Header("视频结束显示的UI")]
    public GameObject startBtn;
    public GameObject quitBtn;
    public GameObject endCoverImage;   

    [Header("点击开始跳转游戏场景索引")]
    public int gameSceneIndex = 1;
    [Header("允许空格跳过视频")]
    public bool allowSkip = true;

    private bool videoComplete;

    void Start()
    {
        startBtn.SetActive(false);
        quitBtn.SetActive(false);
        endCoverImage.SetActive(false);  
        videoComplete = false;

        if (videoPlayer == null)
        {
            Debug.LogError("videoPlayer没有赋值！");
            return;
        }
        if (videoPlayer.clip == null)
        {
            Debug.LogError("VideoPlayer的VideoClip是空，没有拖视频文件！");
            return;
        }

        videoPlayer.loopPointReached += OnVideoFinished;
        videoPlayer.Play();
        Debug.Log("调用VideoPlayer.Play()");
    }

    void Update()
    {
        if (videoComplete) return;
       
        if (allowSkip && Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("按空格跳过视频");
            SkipVideo();
        }
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("视频播放完毕回调触发");
        ShowMenuButtons();
    }

    void SkipVideo()
    {
        if (videoComplete) return;
        videoPlayer.Stop();
        ShowMenuButtons();
    }

    void ShowMenuButtons()
    {
        videoComplete = true;
        videoPlayer.gameObject.SetActive(false); 
        endCoverImage.SetActive(true);           
        startBtn.SetActive(true);
        quitBtn.SetActive(true);
        Debug.Log("显示结束图片、开始/退出按钮");
    }

   
    public void OnClickStartGame()
    {
        SceneManager.LoadScene(gameSceneIndex);
    }

    //退出游戏按钮绑定
    public void OnClickQuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoFinished;
    }
}