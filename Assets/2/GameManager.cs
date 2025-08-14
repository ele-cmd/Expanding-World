using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public GameObject gameOverPanel;

    void Start()
    {
        playerHealth.OnGameOver += ShowGameOverScreen;
        gameOverPanel.SetActive(false); // 初期状態では非表示
    }

    void ShowGameOverScreen()
    {
        Debug.Log("ゲームオーバー画面を表示！");
        gameOverPanel.SetActive(true);
        
    }

    void OnDestroy()
    {
        playerHealth.OnGameOver -= ShowGameOverScreen; // イベントリスナー解除
    }
}