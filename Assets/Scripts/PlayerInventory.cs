using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerInventory: MonoBehaviour
{
    public int NbrOfStone { get; private set; }

    public UnityEvent<PlayerInventory> OnStoneCollected;
    public void StoneCollected()
    {
        NbrOfStone++;
        OnStoneCollected.Invoke(this);
    }
}
