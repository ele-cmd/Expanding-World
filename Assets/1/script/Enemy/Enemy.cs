using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class Enemy : MonoBehaviour
{
    [Header("HP設定")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    
    [Header("攻撃設定")]
    [SerializeField] private float attackRange = 5f; // 攻撃範囲
    [SerializeField] private float attackDamage = 10f; // 攻撃力
    [SerializeField] private float attackInterval1 = 2f; // 攻撃間隔1
    [SerializeField] private float attackDamage2 = 15f; // 攻撃力2
    [SerializeField] private float attackInterval2 = 3f; // 攻撃間隔2
    [SerializeField] private GameObject attackWarningPrefab1; // 攻撃予告エフェクト1のプレハブ
    [SerializeField] private GameObject attackWarningPrefab2; // 攻撃予告エフェクト2のプレハブ
    [SerializeField] private float damageInterval = 0.5f; // ダメージ間隔
    [SerializeField] private float nextAttackTime1 = 0f; // 次の攻撃可能時間1
    [SerializeField] private float nextAttackTime2 = 0f; // 次の攻撃可能時間2
    [SerializeField] private float nextDamageTime = 0f; // 次のダメージ可能時間
    [SerializeField] private float attacktime = 2f; // 攻撃時間
   
    private float attackstarttime; // 攻撃開始時間
    private bool isAttackWarning = false; //パーティカル表示中フラグ
    private int isAttackPattern = 0; //攻撃パターン1フラグ


    public PlayerAttack2 playerattak2;


    // HPバーなどのUI更新用イベント
    public UnityEvent<float> onHealthChanged;
    public UnityEvent onDeath;

    [Header("UI")]
    [SerializeField] private Slider hpSlider; // HPバー用のSlider
    [SerializeField] private TextMeshProUGUI hpText; // HP値表示用のText（オプション）
    [SerializeField] private TextMeshProUGUI damageText;//与えたダメージ/受けたダメージ   
    [SerializeField] private float totalDamage;//合計ダメージ
    [SerializeField] private Slider enemycastBar;//敵の詠唱時間バー 

    private Transform player; // プレイヤーの参照

    // Start is called before the first frame update
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        currentHealth = maxHealth;
        
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHealth;
            hpSlider.value = currentHealth;
        }
        
        // 初期攻撃時間を設定
        nextAttackTime1 = Time.time + attackInterval1;
        nextAttackTime2 = Time.time + attackInterval2;
        
        UpdateHPUI();
    }

    private void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            // 攻撃中フラグをチェック
            if (Time.time >= nextAttackTime1 && !isAttacking1)
            {
                AttackPattern(1);
            }
            /*
            if (Time.time >= nextAttackTime2 && !isAttacking2)
            {
                AttackPattern(2);
            }
            */
        }
        if (enemycastBar != null)
        {
            
            float elapsedTime = Time.time - attackstarttime;
            float progress = Mathf.Clamp01(elapsedTime / attacktime);
            enemycastBar.value = 100 - (progress * 100); // 100から0の範囲で進行状況を反映
            if(enemycastBar.value <= 20) // 詠唱時間が20%以下になったら攻撃予告エフェクトを表示
            {
                isAttackWarning = true;
                if(!isAttackWarning)
                {
                  
                    isAttackWarning = false;
                }
            }
            //詠唱時間が0になったら攻撃予告エフェクトを破棄
        }
            
    }

    private bool isAttacking1 = false;
    private bool isAttacking2 = false;

    private void AttackPattern(int patternNumber)
    {
        GameObject warningPrefab = patternNumber == 1 ? attackWarningPrefab1 : attackWarningPrefab2;
        float damage = patternNumber == 1 ? attackDamage : attackDamage2;
        float interval = patternNumber == 1 ? attackInterval1 : attackInterval2;

        // 攻撃中フラグを設定
        if (patternNumber == 1)
            isAttacking1 = true;
        else
            isAttacking2 = true;

/*
        if (warningPrefab != null)
        {
            
        }
        */
        attackstarttime = Time.time;
        StartCoroutine(AttackRoutine(patternNumber, damage, interval));
    }

    private IEnumerator AttackRoutine(int patternNumber, float damage, float interval)
    {
        isAttackPattern = Random.Range(1, 3);
        // 警告エフェクトの表示時間
        yield return new WaitForSeconds(attacktime);
             if(isAttackPattern == 1)
        {
            Instantiate(attackWarningPrefab1, transform.position, Quaternion.identity);
            yield return new WaitForSeconds(0.5f);
            Destroy(attackWarningPrefab1);
            damage = 10;
        
        }
        if(isAttackPattern == 2)
        {
            Instantiate(attackWarningPrefab2, transform.position, Quaternion.identity);
            yield return new WaitForSeconds(0.5f);
            Destroy(attackWarningPrefab2);
            damage = 100;
        }
       
        // プレイヤーが範囲内にいる場合のみダメージを与える
        if (player != null && Vector3.Distance(transform.position, player.position) <= attackRange)
        {
            CharacterStatusScript playerStatus = player.GetComponent<CharacterStatusScript>();
            if (playerStatus != null)
            {
                playerStatus.Damage((int)damage);
            }
        }

        // 次の攻撃時間を設定し、攻撃中フラグを解除
        if (patternNumber == 1)
        {
            nextAttackTime1 = Time.time + interval;
            isAttacking1 = false;
        }
        else
        {
            nextAttackTime2 = Time.time + interval;
            isAttacking2 = false;
        }
    }

    public void TakeDamage(float damage)
    {
        // ダメージクールタイムチェック
        if (Time.time >= nextDamageTime)
        {
            // 合計ダメージテキストの更新
            totalDamage =totalDamage + damage;

            currentHealth = Mathf.Max(0, currentHealth - damage);
            UpdateHPUI();

            if (currentHealth <= 0)
            {
                Die();
            }

            // 次のダメージ時間を設定
            nextDamageTime = Time.time + damageInterval;
        }
    }

    private void UpdateHPUI()
    {
        // HPバーの更新
        if (hpSlider != null)
        {
            hpSlider.value = currentHealth;
        }

        // HP値テキストの更新（オプション）
        if (hpText != null)
        {
            hpText.text = $"{currentHealth:F0} / {maxHealth:F0}";
        }
        if (damageText != null)
        {
            damageText.text = (totalDamage/Time.time).ToString("F0");
        }
    }

    private void Die()
    {
        onDeath?.Invoke();
        // 死亡時の処理（アニメーション、パーティクル等）
        Destroy(gameObject, 0.1f); // 少し遅延を入れて破壊
    }

    // 現在のHP割合を取得（UI表示用）
    public float GetHealthPercentage()
    {
        return currentHealth / maxHealth;
    }

    // 攻撃範囲の可視化（デバッグ用）
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

}
