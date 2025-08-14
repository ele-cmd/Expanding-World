using UnityEngine;

public class CubeMove : MonoBehaviour
{
    public bool invaded; // 敵キャラの検出範囲に入ったかどうかを記録
    private float speed = 3.0f; // プレイヤーの移動速度

    void Update()
    {
        // キーボードの入力に応じてプレイヤーを移動
        if (Input.GetKey(KeyCode.W))
        {
            transform.position += transform.up * speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.position -= transform.up * speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.position += transform.right * speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.position -= transform.right * speed * Time.deltaTime;
        }
    }

    void OnTriggerStay(Collider other)
    {
        // 敵キャラの検出範囲に入った場合
        if (other.gameObject.name == "CautionArea")
        {
            invaded = true; // 範囲内にいることを記録
        }
    }

    void OnTriggerExit(Collider other)
    {
        // 敵キャラの検出範囲から出た場合
        if (other.gameObject.name == "CautionArea")
        {
            invaded = false; // 範囲外になったことを記録
        }
    }
}