using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    public event Action OnGameOver; // HPがゼロになったら発火するイベント
    public Action<int> OnHealthChanged; // HPが変化したら通知するAction
    public DamageTester IsBarrer;
    public bool isBarrer = false;
    void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth); // 初期HPをUIに通知
        isBarrer = false;

    }

    public void TakeDamage(int damage)
    {
        /*IsBarrer.IsBarrer += Barrer;*/
        if(isBarrer)
        {
            return;
        }
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth); // HPが負の値にならないようにする

        Debug.Log($"ダメージを受けた！現在のHP: {currentHealth}");
        OnHealthChanged?.Invoke(currentHealth); // HP変更イベントを発火

        if (currentHealth <= 0)
        {
            Debug.Log("HPがゼロになった！ゲームオーバー");
            OnGameOver?.Invoke(); // ゲームオーバーイベントを発火
        }
    }

    public void Barrer()
    {
        isBarrer = true;
    }
}