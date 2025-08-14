using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
   public void LoadGame()
    {
        SceneManager.LoadScene("Game"); // Load the game scene
    }
   public void ExitGame()
   {
        Application.Quit();
   }
}
