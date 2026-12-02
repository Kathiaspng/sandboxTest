using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Sources Audio")]
    public AudioSource sfxSource;

    private void OnTriggerEnter(Collider other)
    {
        PlayerInventory playerInventory = other.GetComponent<PlayerInventory>();

        if (playerInventory != null)
        {
            playerInventory.StoneCollected();
            sfxSource.Play();
            gameObject.SetActive(false);
        }
    }
}
