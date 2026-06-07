using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    // This variable holds a reference to the singleton instance of the GameManager class, allowing other scripts to access its functionality and data globally throughout the game.
    public static GameManager Instance;

    //  This variable holds a reference to the PlayerHealth component, which is used to track the player's health and determine when the player has died.
    public PlayerHealth playerHealth;

    public bool isGameOver = false;
    public bool isGameWin = false;

    // These variables hold references to the GameObjects that represent the game over panel, game win panel, and game setting panel in the UI. They are used to show or hide these panels based on the game's state.
    public GameObject gameOverPanel;
    public GameObject gameWinPanel;
    public GameObject gamesettingPanel;


    public GameObject settingButton;
    public GameObject homeButton;
    
    public int EnemyKillCounts = 0;

    // The Awake method is called when the script instance is being loaded. In this method, we assign the current instance of the GameManager to the static Instance variable, ensuring that there is only one instance of the GameManager throughout the game and allowing other scripts to access it globally.
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        if (gameOverPanel != null)
        {
            // Ensure that the game over panel, game win panel, and game setting panel are initially hidden when the game starts
            gameOverPanel.SetActive(false);
            gameWinPanel.SetActive(false);
            gamesettingPanel.SetActive(false);

            settingButton.SetActive(true);

            // Subscribe the onPlayerDied method to the onDied event of the playerHealth component, allowing the GameManager to respond when the player dies by showing the game over panel and handling the game over logic.
            playerHealth.onDied += onPlayerDied;

        }
        else
        {
            Debug.Log("GameOverText is not assigned");
        }

        if (gameWinPanel != null)
        { 
        gameWinPanel.SetActive(false);
        } 
    }

    // This method is called when the player clicks the "Home" button in the game over or game win panels. It logs a message to the console for debugging purposes, loads the scene named "HomeScene"
    // using the SceneManager.LoadScene method, and resets the game's time scale to 1 to ensure that the game runs at normal speed when returning to the home scene.
    public void GoToHome()
    {
        Debug.Log("Go To Home");
        SceneManager.LoadScene("HomeScene");
        Time.timeScale = 1f;
    }

    // This method is called when the player clicks the "Settings" button in the game. It logs a message to the console for debugging purposes, sets the gamesettingPanel GameObject to
    // active to show the settings panel, and pauses the game by setting Time.timeScale to 0, allowing the player to adjust settings without the game progressing in the background.
    public void OpenSettingPanel()
    {
        Debug.Log("Open Setting Panel");
        gamesettingPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void CloseSettingPanel()
    {
        Debug.Log("Close Setting Panel");
        gamesettingPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void ContinueGame()
    {
        Debug.Log("Continue Game");
        gamesettingPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    //  This method is called when the player clicks the "Restart" button in the game over or game win panels. It logs a message to the console for debugging purposes,
    //  reloads the current active scene using the SceneManager.LoadScene method, and resets the game's time scale to 1 to ensure that the game runs at normal speed when restarting.
    public void RestartGame()
    {
        Debug.Log("Restart Game");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        Time.timeScale = 1f;
    }

    // This method is called when an enemy is killed in the game. It increments the EnemyKillCounts variable by 1 and logs the current kill count to the console for debugging purposes.
    public void EnemyKills() 
    {
        // This method is called when an enemy is killed in the game. It increments the EnemyKillCounts variable by 1 and logs
        // the current kill count to the console for debugging purposes.
        EnemyKillCounts++;

        Debug.Log("Enemy Kill Counts: " + EnemyKillCounts);

    }
    void Update()
    {
        if (isGameWin)
            return;

        //  Check if there are any GameObjects in the scene with the tag "Enemy". If there are no enemies left, it means the player
        //  has survived and won the game, so we set the isGameWin flag to true and call the onPlayerSurvive method to handle the victory condition.
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        if (enemies.Length == 0)
        {
            isGameWin = true;

            onPlayerSurvive();
        }
    }

    // This method is called when the player dies in the game. It checks if the game is already over to prevent multiple triggers, then it activates the game over panel, sets the isGameOver flag to true,
    // logs a message to the console for debugging purposes, and pauses the game by setting Time.timeScale to 0, allowing the player to see the game over screen without the game progressing in the background.
    public void onPlayerDied()
    {
        if (isGameOver)
        {
            return;
        }

        gameOverPanel.SetActive(true);
        isGameOver = true;

        Debug.Log("Game Over");

            Time.timeScale = 0f;
    }
    public void onPlayerSurvive()
    {
        if (isGameOver)
        {
            return;
        }

        gameWinPanel.SetActive(true);

        Debug.Log("You are win the game"); 
        
        Time.timeScale = 0f;

       
    }

    // This method is called when the GameManager object is destroyed. It unsubscribes the onPlayerDied method from the onDied event of the playerHealth component to prevent any potential memory leaks or unintended behavior if the GameManager is destroyed while the player is still alive.
    void OnDestroy()
    {
        playerHealth.onDied -= onPlayerDied;
    }
}


