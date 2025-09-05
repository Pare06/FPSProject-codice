using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    void Start()
    {
        Button startBtn = transform.Find("Start").GetComponent<Button>();

        startBtn.onClick.AddListener(StartGame);
    }

    private static void StartGame()
    {
        SceneManager.LoadScene("ArrivalNew", LoadSceneMode.Single);
    }
}
