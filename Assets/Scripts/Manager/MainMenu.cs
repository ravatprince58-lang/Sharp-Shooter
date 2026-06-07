using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    // This variable holds a reference to the setting panel GameObject, which will be shown or hidden
    // when the player interacts with the settings menu
    public GameObject settingPanel;
    public GameObject blurBackground;
    void Start()
    {
        // Ensure that the setting panel and blur background are initially hidden when the main menu is loaded
        settingPanel.SetActive(false);
        blurBackground.SetActive(false);
    }

    // This method is called when the player clicks the "Play" button in the main menu. It uses the Invoke method to delay the execution of
    // the LoadGameScene method by 0.8 seconds, allowing for any button click animations or sound effects to play before transitioning to the game scene.
    public void PlayGame()
    {
        Invoke("LoadGameScene", 0.8f);
    }

    // This method is responsible for loading the game scene when called. It uses the SceneManager.LoadScene method to transition to the scene named "GameScene".
    void LoadGameScene()
    {
        SceneManager.LoadScene("GameScene");
    }

    // This method is called when the player clicks the "Exit" button in the main menu.
    // It calls the Application.Quit method to close the application and logs a message to the console for debugging purposes.
    public void ExitGame()
    {
        Application.Quit();

        Debug.Log("Exit");
    }

    //  This method is called when the player clicks the "Settings" button in the main menu.
    //  It uses the Invoke method to delay the execution of
    public void OpenSettingPanel()
    {
        Invoke("OpenPanel", 0.8f);
    }

    //  This method is responsible for opening the settings panel when called.
    //  It sets the settingPanel GameObject to active, making it visible to the player, and also activates the blurBackground GameObject to create a visual effect that emphasizes the settings panel.
    void OpenPanel()
    {
        Debug.Log("Open Home Setting Panel");
        settingPanel.SetActive(true);
            blurBackground.SetActive(true);
    }

    public void CloseSettingPanel()
    {
        Invoke("ClosePanel", 0.8f);
    }

    void ClosePanel()
    {
        Debug.Log("Close Home Setting Panel");
        settingPanel.SetActive(false);
        blurBackground.SetActive(false);
    }


}
