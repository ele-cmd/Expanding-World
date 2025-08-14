using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Image healthBarFill;
    [SerializeField] private float heightOffset = 2f; // 敵の上部からどれだけ離すか
    
    private Enemy enemy;
    private Camera mainCamera;

    // Start is called before the first frame update
    void Start()
    {
        enemy = GetComponentInParent<Enemy>();
        mainCamera = Camera.main;

        // Enemy.csのイベントを購読
        if (enemy != null)
        {
            enemy.onHealthChanged.AddListener(UpdateHealthBar);
            enemy.onDeath.AddListener(HideHealthBar);
        }
    }

    // Update is called once per frame
    void Update()
    {
        // HPバーが常にカメラの方を向くように
        transform.position = enemy.transform.position + Vector3.up * heightOffset;
        transform.rotation = mainCamera.transform.rotation;
    }

    private void UpdateHealthBar(float healthPercentage)
    {
        healthBarFill.fillAmount = healthPercentage;
    }

    private void HideHealthBar()
    {
        gameObject.SetActive(false);
    }
}
