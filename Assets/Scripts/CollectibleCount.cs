using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    private TextMeshProUGUI StoneText;

    void Start()
    {
        StoneText = GetComponent<TextMeshProUGUI>();
    }

    public void UpdateStoneText(PlayerInventory playerInventory)
    {
        StoneText.text = playerInventory.NbrOfStone.ToString();
    }
}
