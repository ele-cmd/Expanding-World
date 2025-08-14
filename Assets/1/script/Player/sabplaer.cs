using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sabplaer : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f; // 移動速度

    void Update()
    {
        // 水平方向の入力を取得（A,Dキー）
        float horizontalInput = Input.GetAxis("Horizontal");
        // 垂直方向の入力を取得（W,Sキー）
        float verticalInput = Input.GetAxis("Vertical");

        // 移動方向のベクトルを作成
        Vector3 movement = new Vector3(horizontalInput, 0f, verticalInput);
        
        // 移動を実行（Time.deltaTimeを掛けることでフレームレート非依存の移動に）
        transform.Translate(movement * moveSpeed * Time.deltaTime);
    }
}