using UnityEngine;
using TMPro;

public class UIResource : MonoBehaviour
{
    public TextMeshProUGUI woodText;

    void Update()
    {
        if (VillageStorage.Instance != null)
        {
            woodText.text = "Wood: " + VillageStorage.Instance.wood;
        }
    }
}