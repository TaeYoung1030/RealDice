using System.Collections;
using UnityEngine;

public class EnemySound : MonoBehaviour
{
    [SerializeField] AudioSource sfxSource;

    [Header("Clips")]
    [SerializeField] AudioClip attackClip;
    [SerializeField] AudioClip deathClip;
    [SerializeField] AudioClip hurtClip;
    [SerializeField] AudioClip detectedClip;

    [SerializeField] AudioClip spawnClip;
    [SerializeField] AudioClip[] ambientClips;
    [SerializeField] float minAmbientInterval = 4f;
    [SerializeField] float maxAmbientInterval = 8f;

    private Coroutine ambientCoroutine;

    public void PlayAttack()
    {
        sfxSource.PlayOneShot(attackClip);
    }

    public void PlayHurt()
    {
        sfxSource.PlayOneShot(hurtClip);
    }

    public void PlayDeath()
    {
        sfxSource.PlayOneShot(deathClip);
    }

    public void PlayDetected()
    {
        sfxSource.PlayOneShot(detectedClip);
    }

    public void PlaySpawn()
    {
        sfxSource.PlayOneShot(spawnClip);
    }

    public void StartRoutine()
    {
        if (ambientCoroutine != null)
            return;

        ambientCoroutine = StartCoroutine(AmbientRoutine());
    }

    public void StopRoutine()
    {
        if (ambientCoroutine != null)
        {
            StopCoroutine(ambientCoroutine);
            ambientCoroutine = null;
        }
    }

    public IEnumerator AmbientRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(minAmbientInterval, maxAmbientInterval));

            AudioClip clip =
                ambientClips[Random.Range(0, ambientClips.Length)];

            sfxSource.PlayOneShot(clip);
        }
    }
}
