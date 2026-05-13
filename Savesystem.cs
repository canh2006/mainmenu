using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveSystem : MonoBehaviour
{
    public static void SaveGame()
    {
        string currentScene =
            SceneManager.GetActiveScene().name;

        PlayerPrefs.SetString(
            "SavedScene",
            currentScene
        );

        PlayerPrefs.Save();

        Debug.Log("Game Saved");
    }

    public static void LoadGame()
    {
        string savedScene =
            PlayerPrefs.GetString(
                "SavedScene",
                "SampleScene"
            );

        SceneManager.LoadScene(savedScene);
    }
}
