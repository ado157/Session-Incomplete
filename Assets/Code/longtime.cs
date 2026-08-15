using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class longtime : MonoBehaviour
{
    [Header("计时设置")]
    public float triggerTime = 10f;       //倒计时多少秒触发音频
    [Header("音频")]
    public AudioSource audioSource;
    public AudioClip triggerClip;

    private float currentTimer;
    private bool hasTriggered;

    void OnEnable()
    {
        //物体被激活时开启计时
        hasTriggered = false;
    }

    void Update()
    {
        if (hasTriggered) return;

        currentTimer += Time.deltaTime;

        if (currentTimer >= triggerTime)
        {
            PlayTriggerAudio();
            hasTriggered = true;
        }
    }

    void PlayTriggerAudio()
    {
        if (audioSource != null && triggerClip != null)
        {
            audioSource.PlayOneShot(triggerClip);
        }
    }

    /// <summary>手动重置计时器，外部可以调用</summary>
    public void ResetTimer()
    {
        currentTimer = 0;
        hasTriggered = false;
    }

    void OnDisable()
    {
        //物体隐藏，计时不清零；再次显示继续之前的时间
        //如果你希望隐藏就清零计时，解开下面注释
        //ResetTimer();
    }
}