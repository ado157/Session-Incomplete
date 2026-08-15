using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EvictSystem : MonoBehaviour
{
    [Header("引用敌人控制器")]
    public Enemy enemyController;

    [Header("驱赶UI滑块")]
    public Slider evictSlider;
    [Tooltip("滑块达到这个值才算正在蓄力驱赶（填1，拉到最大）")]
    public float sliderActivateThreshold = 0.99f;

    [Header("驱赶音效设置")]
    public AudioSource evictAudioSource;
    public AudioClip evictSound;
    [Tooltip("音效单次播放时长")]
    public float evictSoundPlayLength = 1f;

    [Header("蓄力&冷却参数")]
    [Tooltip("持续按住满多少秒触发驱逐")]
    public float needHoldTime = 1.5f;
    [Tooltip("滑块持续按住最大允许时长，超过强制进入冷却")]
    public float maxHoldTime = 3f;
    [Tooltip("驱逐成功后冷却时长 / 超时时冷却时长")]
    public float skillCooldown = 3f;

    private float skillCooldownTimer;
    private bool isSkillCooldown;

    private float totalHoldTime;

    private float evictSoundPlayTimer;
    private bool isEvictSoundPlaying;

    void Start()
    {
        isSkillCooldown = false;
        skillCooldownTimer = 0;
        totalHoldTime = 0;
        evictSoundPlayTimer = 0;
        isEvictSoundPlaying = false;

        if (evictSlider != null)
        {
            evictSlider.value = 0;
        }
    }

    void Update()
    {
        if (enemyController != null && enemyController.isGameOver)
            return;

        if (isSkillCooldown)
        {
            skillCooldownTimer -= Time.deltaTime;
            if (skillCooldownTimer <= 0)
            {
                isSkillCooldown = false;
                totalHoldTime = 0;
                Debug.Log("驱赶技能冷却结束，可以再次蓄力");
            }

            if (evictSlider != null) evictSlider.value = 0;
            return;
        }

        bool isSliderFullyPulled = evictSlider != null && evictSlider.value >= sliderActivateThreshold;

        if (isSliderFullyPulled)
        {
            totalHoldTime += Time.deltaTime;

            //条件1：达到1.5秒
            if (totalHoldTime >= needHoldTime)
            {
                DoEvictEnemy();
                return;
            }

            //条件2：按住超过最大允许3秒，强制进入3秒冷却
            if (totalHoldTime >= maxHoldTime)
            {
                isSkillCooldown = true;
                skillCooldownTimer = skillCooldown;
                totalHoldTime = 0;

                evictAudioSource?.Stop();
                isEvictSoundPlaying = false;

                Debug.Log($"⚠按住超过最大{maxHoldTime}秒，强制进入{skillCooldown}s冷却");
                return;
            }

            //音效循环播放
            if (!isEvictSoundPlaying)
            {
                if (evictAudioSource != null && evictSound != null)
                {
                    evictAudioSource.clip = evictSound;
                    evictAudioSource.Play();
                    isEvictSoundPlaying = true;
                    evictSoundPlayTimer = 0;
                }
            }

            if (isEvictSoundPlaying)
            {
                evictSoundPlayTimer += Time.deltaTime;
                if (evictSoundPlayTimer >= evictSoundPlayLength)
                {
                    evictAudioSource?.Stop();
                    isEvictSoundPlaying = false;
                }
            }
        }
        else
        {
            //松开滑块全部重置，不进入冷却
            totalHoldTime = 0;
            evictSoundPlayTimer = 0;
            isEvictSoundPlaying = false;
            evictAudioSource?.Stop();
        }
    }

    void DoEvictEnemy()
    {
        if (enemyController == null) return;

        //【核心修改】只有5号房间才能驱逐
        if (enemyController.enemyCurrentRoom != 5)
        {
            Debug.Log("❌不在5号房间，无法执行驱逐");
            totalHoldTime = 0;
            evictAudioSource?.Stop();
            isEvictSoundPlaying = false;
            return;
        }

        //5号房间，执行驱逐逻辑
        enemyController.enemyCurrentRoom = 1;

        isSkillCooldown = true;
        skillCooldownTimer = skillCooldown;
        totalHoldTime = 0;

        evictAudioSource?.Stop();
        isEvictSoundPlaying = false;

        Debug.Log($"✅蓄力满{needHoldTime}秒！5号房间驱逐成功，敌人退回房间1，进入{skillCooldown}s冷却");
    }

    private void OnDestroy()
    {
        evictAudioSource?.Stop();
    }
}