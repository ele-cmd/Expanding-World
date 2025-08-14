using UnityEngine;

public class GameController : MonoBehaviour
{
    public ButtonManager buttonManager;
    private int score = 0;
    private bool isbarrer = false;
    

    void Start()
    {
        // ボタンが押されたらスコアを増やす処理を登録
        buttonManager.SetButtonAction(() => IncreaseScore());
        buttonManager.KeyAction(() => keybarrer());
    }

    void IncreaseScore()
    {
        if(!isbarrer)
        {
            score += 10;
            Debug.Log($"スコア: {score}");
        }
        
    }

    void keybarrer()
    {
        isbarrer = true;
    }
}