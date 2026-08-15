using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    [Header("敌人所在房间")]
    public int enemyCurrentRoom = 1;
    public int maxRoom = 6;
    public float minMoveInterval = 1.5f;
    public float maxMoveInterval = 4f;

    [Header("开局冷却时间")]
    public float initialDelay = 10f;
    private float startDelayTimer;

    [Header("回到1房间：有概率触发3秒冷却")]
    public float evictCooldownTime = 3f;
    public float evictProbability = 0.3f;
    private bool isEvictCooldown;
    private float evictCooldownTimer;

    private int lastRoom;

    private float timer;
    private float nextMoveTime;
    public bool isGameOver = false;

    [Header("游戏失败后延迟多少秒跳转场景")]
    public float sceneDelay = 10f;
    private float sceneDelayTimer;
    private bool startSceneDelay;

    [Header("敌人加速机制")]
    [Tooltip("触发加速的概率(0‑1)")]
    public float speedUpChance = 0.3f;
    [Tooltip("加速状态下移动间隔")]
    public float speedUpInterval = 1f;
    private bool isSpeedUp;

    public Animator enemyAnimator;
    public Image deathPopupImage;

    public AudioSource audioSource;
    public AudioClip roomMoveSound;
    public AudioClip roomSpeedUpSound;
    public AudioClip room5Sound;     //5号房间专属音频
    public AudioClip deathSound;

    [Header("音效最多播放时长(秒)")]
    public float audioPlayDuration = 2f;
    [Header("音量设置：2号房间最小，6号房间最大")]
    public float minVolumeRoom2 = 0.2f;
    public float maxVolumeRoom6 = 1.0f;

    [Header("游戏计时UI")]
    public Text timeText;
    private float gameTime;


    void Start()
    {
        startDelayTimer = initialDelay;
        gameTime = 0;
        isEvictCooldown = false;
        evictCooldownTimer = 0;
        lastRoom = enemyCurrentRoom;

        startSceneDelay = false;
        sceneDelayTimer = 0;
        isSpeedUp = false;

        SetNextRandomMoveTime();
    }

    void Update()
    {
        if (!isGameOver)
        {
            gameTime += Time.deltaTime;
            UpdateTimeDisplay();
        }

        if (enemyCurrentRoom == 1 && lastRoom != 1)
        {
            float rand = Random.value;
            if (rand <= evictProbability)
            {
                isEvictCooldown = true;
                evictCooldownTimer = evictCooldownTime;
                Debug.Log($"敌人回到房间1，触发{evictCooldownTime}秒冷却");
            }
            else
            {
                Debug.Log("敌人回到房间1，本次不触发冷却");
            }
        }
        lastRoom = enemyCurrentRoom;

        //===== 房间1 Debug信息 =====
        if (enemyCurrentRoom == 1)
        {
            if (isEvictCooldown)
            {
                Debug.Log("【房间1状态】目前在第一个房间冷却");
            }
            else
            {
                Debug.Log("【房间1状态】目前在第一个房间，正常待命");
            }
        }

        if (isEvictCooldown)
        {
            evictCooldownTimer -= Time.deltaTime;
            if (evictCooldownTimer <= 0)
            {
                isEvictCooldown = false;
                timer = 0;
                SetNextRandomMoveTime();
                Debug.Log("驱散冷却结束，敌人重新出动");
            }
            return;
        }

        if (startDelayTimer > 0)
        {
            startDelayTimer -= Time.deltaTime;
            return;
        }

        if (isGameOver)
        {
            AnimatorStateInfo curState = enemyAnimator.GetCurrentAnimatorStateInfo(0);
            //死亡动画播放完毕，开启10秒倒计时
            if (curState.IsName("Death") && curState.normalizedTime >= 0.99f && !startSceneDelay)
            {
                if (deathPopupImage != null)
                    deathPopupImage.gameObject.SetActive(true);

                startSceneDelay = true;
                sceneDelayTimer = sceneDelay;
                Debug.Log($"死亡动画结束，等待{sceneDelay}秒后跳转GameOver场景");
            }

            //倒计时执行
            if (startSceneDelay)
            {
                sceneDelayTimer -= Time.deltaTime;
                if (sceneDelayTimer <= 0)
                {
                    SceneManager.LoadScene(2);
                }
            }
            return;
        }

        timer += Time.deltaTime;
        if (timer >= nextMoveTime)
        {
            EnemyMoveForward();
            if (enemyCurrentRoom != 5)
            {
                float randomVal = Random.value;
                if (randomVal <= speedUpChance)
                {
                    Debug.Log("敌人触发加速！移动间隔变为1秒");
                    nextMoveTime = speedUpInterval;
                    isSpeedUp = true;
                }
                else
                {
                    SetNextRandomMoveTime();
                    isSpeedUp = false;
                }
            }
            else
            {
                SetNextRandomMoveTime();
                isSpeedUp = false;
            }
            timer = 0;
        }
    }


    void UpdateTimeDisplay()
    {
        if (timeText == null) return;
        int minutes = Mathf.FloorToInt(gameTime / 60);
        int seconds = Mathf.FloorToInt(gameTime % 60);
        timeText.text = $"{minutes:D2}:{seconds:D2}";
    }

    void EnemyMoveForward()
    {
        if (enemyCurrentRoom < maxRoom)
        {
            enemyCurrentRoom += 1;
            Debug.Log($"敌人前进，房间:{enemyCurrentRoom}");
            PlayRoomMoveAudio();
            CheckGameLose();
        }
    }

    void PlayRoomMoveAudio()
    {
        if (audioSource == null) return;

        AudioClip clipToPlay;

        //进入5号房间优先播放5号专属音频
        if (enemyCurrentRoom == 5 && room5Sound != null)
        {
            clipToPlay = room5Sound;
        }
        else if (isSpeedUp && roomSpeedUpSound != null)
        {
            clipToPlay = roomSpeedUpSound;
        }
        else if (roomMoveSound != null)
        {
            clipToPlay = roomMoveSound;
        }
        else
        {
            return;
        }

        // 计算音量：房间2最小，房间6最大
        int room = enemyCurrentRoom;
        float volume;
        if (room <= 2)
        {
            volume = minVolumeRoom2;
        }
        else if (room >= 6)
        {
            volume = maxVolumeRoom6;
        }
        else
        {
            //2‑6之间线性插值
            float t = (room - 2f) / (6f - 2f);
            volume = Mathf.Lerp(minVolumeRoom2, maxVolumeRoom6, t);
        }
        audioSource.volume = volume;

        CancelInvoke(nameof(StopAudio));
        audioSource.clip = clipToPlay;
        audioSource.Play();
        Invoke(nameof(StopAudio), audioPlayDuration);
    }

    void StopAudio()
    {
        if (audioSource != null)
            audioSource.Stop();
    }

    void PlayDeathAudio()
    {
        if (audioSource != null && deathSound != null)
        {
            CancelInvoke(nameof(StopAudio));
            audioSource.volume = 1f; //死亡音效固定满音量
            audioSource.PlayOneShot(deathSound);
        }
    }

    void SetNextRandomMoveTime()
    {
        nextMoveTime = Random.Range(minMoveInterval, maxMoveInterval);
    }

    void CheckGameLose()
    {
        if (enemyCurrentRoom == maxRoom && !isGameOver)
        {
            isGameOver = true;
            Debug.Log("敌人抵达房间6，触发Death动画");
            enemyAnimator.SetTrigger("Death");
            PlayDeathAudio();
        }
    }

    private void OnDestroy()
    {
        CancelInvoke(nameof(StopAudio));
    }

    // GameOver场景的按钮调用这个，回到游戏主场景
    public void RestartGame()
    {
        SceneManager.LoadScene(2);
    }
}