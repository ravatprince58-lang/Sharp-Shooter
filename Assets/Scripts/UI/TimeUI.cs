using TMPro;
using UnityEngine;

public class TimeUI : MonoBehaviour
{

    public float survivalTime = 0;
    public bool isGameOver = false;

    // This variable holds a reference to the TextMeshProUGUI component that will display the survival time on the UI
    public TextMeshProUGUI TimeText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Game Start");
        //  Initialize the survival time and update the UI text to show the initial time
        TimeText.text = "Time = 0";
    }

    // Update is called once per frame
    void Update()
    {
        if (!isGameOver)
        {
            survivalTime += Time.deltaTime;
            TimeText.text = "Time :" + survivalTime;

            // Check if the survival time has reached or exceeded 90 seconds, and if so, trigger the
            // onPlayerSurvive event in the GameManager and set the game over flag to true
            if (survivalTime >= 90)
            {
                {
                    // Call the onPlayerSurvive method in the GameManager to handle the player's victory condition
                    GameManager.Instance.onPlayerSurvive();
                    isGameOver = true;
                }


            }
        }
        
    }
}
