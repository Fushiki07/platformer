using UnityEngine;

public class Sfx : MonoBehaviour
{
    static Sfx I;
    [SerializeField] AudioClip jump, coin, stomp, hit, win, music;
    AudioSource sfxSource, musicSource;

    void Awake()
    {
        I = this;
        sfxSource = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.volume = 0.25f;
        if (music != null) musicSource.Play();
    }

    static void Play(AudioClip c) { if (I != null && c != null) I.sfxSource.PlayOneShot(c); }
    public static void PlayJump()  { if (I != null) Play(I.jump); }
    public static void PlayCoin()  { if (I != null) Play(I.coin); }
    public static void PlayStomp() { if (I != null) Play(I.stomp); }
    public static void PlayHit()   { if (I != null) Play(I.hit); }
    public static void PlayWin()   { if (I != null) Play(I.win); }
}