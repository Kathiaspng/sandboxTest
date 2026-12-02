using UnityEngine;

public class TriggerMusique : MonoBehaviour
{
    [Header("Sources Audio")]
    public AudioSource musiqueSource;
    public AudioSource sfxSource;

    [Header("Réglages")]
    public AudioClip musiqueALancer;
    public bool couperSfxDeBase = false;

    private bool dejaDeclenche = false;

    private void OnTriggerEnter(Collider other)
    {
        if (dejaDeclenche || !other.CompareTag("Player")) return;

        dejaDeclenche = true;

        if (couperSfxDeBase && sfxSource != null)
        {
            sfxSource.Stop();
        }

        if (musiqueSource != null && musiqueALancer != null)
        {
            musiqueSource.clip = musiqueALancer;
            musiqueSource.Play();
        }
    }
}