using UnityEngine;

public class TriggerMusique : MonoBehaviour
{
    [Header("Sources Audio")]
    public AudioSource musiqueSource; // L'AudioSource dédiée à la musique
    public AudioSource sfxSource;     // Optionnel : l'AudioSource du SFX de base

    [Header("Réglages")]
    public AudioClip musiqueALancer;
    public bool couperSfxDeBase = false; // Cochez si le SFX doit s'arrêter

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