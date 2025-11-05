using UnityEngine;

public class GameOverUI : MonoBehaviour
{

    private void Start()
    {
        GameManager.Instance.OnGameOver += Instance_OnGameOver;
        Hide();
    }

    private void Instance_OnGameOver(object sender, System.EventArgs e)
    {
        Show();
    }

    

    private void Show()
    {
               gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
