using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UMA : MonoBehaviour
{
    [Header("¼ÆÊ±ÉèÖÃ")]
    public float triggerTime = 10f;       
    [Header("ÒôÆµ")]
    public AudioSource audioSource;
    public AudioClip triggerClip;

    private float currentTimer;
    private bool hasTriggered;

    void OnEnable()
    {
       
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

    
    public void ResetTimer()
    {
        currentTimer = 0;
        hasTriggered = false;
    }

    void OnDisable()
    {
        
    }
}