using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public static GameOverUI instance;
    public TextMeshProUGUI gameOverText;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    private void Start()
    {
        if (gameOverText != null)
            gameOverText.enabled = false;
    }

    public static void ShowGameOver()
    {
        if (instance != null && instance.gameOverText != null)
        {
            instance.gameOverText.enabled = true;
            instance.gameOverText.text = "GAME OVER";
        }
    }

    public static void HideGameOver()
    {
        if (instance != null && instance.gameOverText != null)
        {
            instance.gameOverText.enabled = false;
        }
    }
}
