using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class KillScreen : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Button lobby = transform.Find("LobbyButton").GetComponent<Button>();
        Button retry = transform.Find("RetryButton").GetComponent<Button>();

        lobby.onClick.AddListener(ReturnToLobby);
        retry.onClick.AddListener(() => RestartGame(GameManager.Run.Seed));
    }

    private static void ReturnToLobby()
    {
        SceneManager.LoadScene("ArrivalNew");
    }

    private static void RestartGame(int seed)
    {
        GameManager.Seed = seed;
        GameManager.NewRun();
        SceneManager.LoadScene("idk3");
    }
}
