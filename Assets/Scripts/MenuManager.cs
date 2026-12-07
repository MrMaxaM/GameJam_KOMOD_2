using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    public static GameSessionManager Instance;

    public void QuitGame()
    {
        TumbleweedTransition.Instance.QuitGame();
    }

    public void StartGame()
    {
        TumbleweedTransition.Instance.LoadScene("Intro");
    }
}