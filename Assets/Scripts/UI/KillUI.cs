using TMPro;
using UnityEngine;

public class KillUi : MonoBehaviour
{
    public TextMeshProUGUI killText;

    void Update()
    {
        // Update the kill count text on the UI by retrieving the current
        // enemy kill count from the GameManager instance
        killText.text = "Kills: " + GameManager.Instance.EnemyKillCounts;
    }
}
