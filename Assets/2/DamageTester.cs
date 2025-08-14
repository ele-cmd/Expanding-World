using UnityEngine;
using System;

public class DamageTester : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public event Action IsBarrer; //バリア発動

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            playerHealth.TakeDamage(20); // 20ダメージを受ける
        }
         if (Input.GetKeyDown(KeyCode.Alpha1))
        {
           IsBarrer?.Invoke();
        }
    }
}