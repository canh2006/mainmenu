using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MainMenu : MonoBehaviour
{
     public Button continueButton;

    void Start()
    {
        // Nếu chưa có save
        if (!PlayerPrefs.HasKey("SavedScene"))
        {
            continueButton.interactable = false;
        }
    }
    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
    
     public void ContinueGame()
    {
        SaveSystem.LoadGame();
    }


    public void QuitGame()
    {
        Application.Quit();

        Debug.Log("Game Closed");
    }
}
