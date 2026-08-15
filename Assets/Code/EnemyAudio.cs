using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip roomMoveSound;
    public AudioClip roomSpeedUpSound;
    public AudioClip room5Sound;
    public AudioClip deathSound;

    [Header("音效最多播放时长(秒)")]
    public float audioPlayDuration = 2f;
    [Header("音量设置：2号房间最小，6号房间最大")]
    public float minVolumeRoom2 = 0.2f;
    public float maxVolumeRoom6 = 1.0f;


    public void PlayRoomMoveAudio(int currentRoom, bool isSpeedUp)
    {
        if (audioSource == null) return;

        AudioClip clipToPlay;

        if (currentRoom == 5 && room5Sound != null)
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

        int room = currentRoom;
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
            float t = (room - 2f) / (6f - 2f);
            volume = Mathf.Lerp(minVolumeRoom2, maxVolumeRoom6, t);
        }
        audioSource.volume = volume;

        CancelInvoke(nameof(StopAudio));
        audioSource.clip = clipToPlay;
        audioSource.Play();
        Invoke(nameof(StopAudio), audioPlayDuration);
    }

    public void PlayDeathAudio()
    {
        if (audioSource != null && deathSound != null)
        {
            CancelInvoke(nameof(StopAudio));
            audioSource.volume = 1f;
            audioSource.PlayOneShot(deathSound);
        }
    }

    void StopAudio()
    {
        if (audioSource != null)
            audioSource.Stop();
    }

    private void OnDestroy()
    {
        CancelInvoke(nameof(StopAudio));
    }

    public void StopAllEnemyAudio()
    {
        //停止移动、脚步声等所有音频源
        foreach (var src in GetComponents<AudioSource>())
        {
            src.Stop();
        }
    }
}