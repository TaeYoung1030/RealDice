using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [SerializeField] AudioSource bgmSource;
    [SerializeField] AudioSource chaseBgmSource;
    [SerializeField] AudioSource itemPickSource;

    [SerializeField] AudioClip normalBgm;
    [SerializeField] AudioClip chaseBgm;

    [SerializeField] AudioClip itemPickUpClip;

    private void Awake()
    {
        Instance = this;
    }


    public void PlayNormalBgm()
    {
        bgmSource.clip = normalBgm;
        bgmSource.loop = true;
        bgmSource.Play();

        chaseBgmSource.Stop();
    }

    public void StartChaseBgm()
    {
        if(chaseBgmSource.clip != chaseBgm)
        {
            chaseBgmSource.clip= chaseBgm;
            chaseBgmSource.loop = true;
        }

        if(!chaseBgmSource.isPlaying)
            chaseBgmSource.Play();
    }

    public void PlayItemPickUp()
    {
        itemPickSource.PlayOneShot(itemPickUpClip);
    }

    public void StopChaseBgm()
    {
        chaseBgmSource.Stop();
    }

}
