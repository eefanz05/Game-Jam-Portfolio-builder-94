using UnityEngine;
using UnityEngine.SceneManagement;

public class sceneChangeOnButtonPress : MonoBehaviour
{
    public void changeToMainGame()
    {
        SceneManager.LoadScene("MainGame");
    }
    public void changeToTutorial()
    {
        SceneManager.LoadScene("Tutorial");
    }
}
