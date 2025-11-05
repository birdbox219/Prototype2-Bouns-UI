using TMPro;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreTextMesh;
    [SerializeField] private TextMeshProUGUI LivesTextMesh;

    private void Start()
    {
        GameManager.Instance.OnAddScore += Instance_OnAddScore;
        GameManager.Instance.OnPlayerHit += Instance_OnPlayerHit;
        GameManager.Instance.OnGameOver += Instance_OnGameOver; ;
        Show();
        LivesTextMesh.text = GameManager.Instance.GetLives().ToString();
        scoreTextMesh.text = GameManager.Instance.GetScore().ToString();

    }

    private void Instance_OnGameOver(object sender, System.EventArgs e)
    {
        Hide();
    }

    private void Instance_OnPlayerHit(object sender, System.EventArgs e)
    {
        LivesTextMesh.text = GameManager.Instance.GetLives().ToString();
    }

    private void Instance_OnAddScore(object sender, System.EventArgs e)
    {
        scoreTextMesh.text =  GameManager.Instance.GetScore().ToString();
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
