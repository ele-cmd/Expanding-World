using System;
using UnityEngine;
using UnityEngine.UI;

public class ButtonManager : MonoBehaviour
{
    public Button myButton; // ヒエラルキーにあるUIボタンをアタッチする
    public Action onButtonClick; // ボタンがクリックされたときのAction
    public Action onkeypres;

    void Start()
    {
        // ボタンがクリックされたらActionを実行
        myButton.onClick.AddListener(() => onButtonClick?.Invoke());   
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            onkeypres?.Invoke();
        }
        
    }

    public void SetButtonAction(Action action)
    {
        onButtonClick = action; // ボタンの処理を設定
    }

    public void KeyAction(Action action)
    {
        onkeypres = action; // ボタンの処理を設定
    }
   
}