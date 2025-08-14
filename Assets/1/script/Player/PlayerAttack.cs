using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // TextMeshProを使用するために追加
using UnityEngine.Events;
using UnityEngine.UI;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float attackRange = 10f; // 攻撃可能な範囲
    [SerializeField] private float damage = 10f;//Random.Range(0f, 100f);
    [SerializeField] private int damage2 = 20;  //与えるダメージ
    [SerializeField] private TargetSystem targetSystem; // ターゲットシステム
    [SerializeField] private float attackCooldown = 2f; // 攻撃のクールタイム（秒）
    [SerializeField] private float attack2Cooldown = 2f; // 攻撃2のクールタイム（秒）
    [SerializeField] private float teleportCooldown = 5f; // テレポートのクールタイム（秒）
    [SerializeField] private TextMeshProUGUI attackCooldownText; // 攻撃のクールタイム表示用テキスト
    [SerializeField] private TextMeshProUGUI attack2CooldownText; // 攻撃2のクールタイム表示用テキスト
    [SerializeField] private TextMeshProUGUI teleportCooldownText; // テレポートのクールタイム表示用テキスト
    [SerializeField] private TextMeshProUGUI skillText; // スキルの表示用テキスト
    [SerializeField] private TextMeshProUGUI mageboostText; // マジックブーストの表示用テキスト
    [SerializeField] private TextMeshProUGUI mageboosttimeText; // マジックブーストのタイム表示用テキスト
    [SerializeField] private TextMeshProUGUI castspeedText;   //詠唱速度の表示用テキスト
    [SerializeField] private GameObject fireballPrefab; // ファイヤーボールのプレハブ
    [SerializeField] private Transform fireballSpawnPoint; // ファイヤーボールの発射位置
    [SerializeField] private float fireballSpeed = 10f; // ファイヤーボールの速度
    [SerializeField] private TextMeshProUGUI fireballCooldownText; // ファイヤーボールのクールタイム表示用テキスト
    [SerializeField] private Animator animator; // アニメーションを制御するためのAnimatorコンポーネント
    [SerializeField] private float startcastspeed = 1f; // 詠唱速度の初期値
    [SerializeField] public float castspeed = 1f; // 詠唱速度
    [SerializeField] public float fireballAnimationDuration = 3f; // ファイヤーボール詠唱時間、クールタイム

    private float lastAttackTime; // 最後に攻撃した時間
    private float lastAttack2Time; // 最後に攻撃2を行った時間
    private float lastTeleportTime; // 最後にテレポートした時間
    public float lastFireballTime; // 最後にファイヤーボールを放った時間
    public float lastMageboostTime; // 最後にマジックブーストを使用した時間
    public bool isCastingFireball = false; // ファイヤーボール詠唱中かどうか
    public float fireballAnimationStartTime; // ファイヤーボールアニメーションの開始時間
    public Fireball fireballScript; 
    //public Slider castBar;
    
    private float currentskill; //現在のスキル番号
    public int currentfireballpower = 1; //現在のファイヤーボールのパワー
    private int mageboostpower = 1; //マジックブーストのパワー
    private bool mageboost = false; //マジックブースト中かどうか
    private float mageboosttime = 5f; //マジックブーストのタイム
    private float castspeedboost = 0.05f; //詠唱速度ブースト
    
    

    // デバッグ用に攻撃範囲を可視化
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 1キーで攻撃
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ShootFireball(1);
            currentfireballpower = 1;   
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ShootFireball(2);
            currentfireballpower = 2;
        }
        // 3つのキー（Q, W, E）を同時に押すとテレポート
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            Teleport();
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            tesskill();
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            Attack(); 
             
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            changeSkill();
        }
         if (Input.GetKeyDown(KeyCode.R) && mageboostpower == 10)
        {
            ShootFireball(3);
            currentfireballpower = 3;
        }
        updatemageboosttime();
        // クールタイムの表示を更新
        UpdateCooldownTexts();
        //時間表示
       // Debug.Log(Time.time);
        
    }
    //3秒間ファイヤーショットが撃たれなければマジックブーストが解除される
    void updatemageboosttime()
    {
        //もしマジックブーストタイムが0秒になるか、マジックブーストが解除された場合
        if(Time.time - lastMageboostTime > mageboosttime  || mageboost == false)
        {
            mageboostpower = 0;
            castspeed = startcastspeed;
            // fireballAnimationDuration はリセットしない。クールダウン表示用に元の値を保持する
            mageboost = false;
            mageboostText.text = mageboostpower.ToString();
            Debug.Log(Time.time - lastMageboostTime);
        }
    }

    void Attack()
    {
        // クールタイム中かチェック
        if (Time.time - lastAttackTime < attackCooldown)
        {
            return; // クールタイム中なら攻撃しない
        }

        Transform target = targetSystem.GetCurrentTarget();
        
        if (target != null)
        {
            // ターゲットとの距離を計算
            float distanceToTarget = Vector3.Distance(transform.position, target.position);

            // 攻撃範囲内かチェック
            if (distanceToTarget <= attackRange)
            {
                Enemy enemy = target.GetComponent<Enemy>();
                if (enemy != null)
                {
                    // アニメーションを再生し、遅延後にファイヤーボールを放つ
                    if (animator != null)
                    {
                        fireballAnimationDuration = 5f*castspeed;
                        animator.speed = fireballAnimationDuration;
                        Debug.Log($"再生時間は{fireballAnimationDuration}秒です。");
                        animator.SetBool("IsCastingFireball", true);
                        StartCoroutine(ResetAnimation(fireballAnimationDuration)); // 設定した時間後にアニメーションをリセット
                    }
                    
                    StartCoroutine(DelayedFireball(fireballAnimationDuration)); // 設定した時間の遅延
                    fireballAnimationStartTime = Time.time; // アニメーション開始時間を記録
                    isCastingFireball = true; // 詠唱中フラグを立てる
                    enemy.TakeDamage(damage);
                    lastAttackTime = Time.time; // 攻撃時間を更新
                }
            }
        }
    }

    void Attack2()
    {
         Debug.Log(isCastingFireball);
        // クールタイム中かチェック
        if (Time.time - lastAttack2Time < attack2Cooldown)
        {
            return; // クールタイム中なら攻撃しない
        }

        // プレイヤーのHPを回復
        CharacterStatusScript playerStatus = GetComponent<CharacterStatusScript>();
        if (playerStatus != null)
        {
            playerStatus.Damage(damage2); // damage2が負の値なので、負の負で正の値として回復
            lastAttack2Time = Time.time; // 攻撃時間を更新
        }
    }

    // 攻撃エフェクトの表示（オプション）
    void ShowAttackEffect(Vector3 targetPosition)
    {
        // ここにエフェクトの実装を追加
        // 例：パーティクル、ラインレンダラー、アニメーションなど
        Debug.DrawLine(transform.position, targetPosition, Color.red, 0.1f);
    }
    
    // テレポート機能
    void Teleport()
    {
        // クールタイム中かチェック
        if (Time.time - lastTeleportTime < teleportCooldown)
        {
            return; // クールタイム中ならテレポートしない
        }

        transform.position = new Vector3(8, 0, 9);
        // プレイヤーの前方15mにテレポート
        /*
        Vector3 teleportPosition = transform.position + transform.forward * 15f;
        transform.position = teleportPosition;
        */
        lastTeleportTime = Time.time; // テレポート時間を更新
        
    }

     void tesskill()
    {
        // クールタイム中かチェック
        if (Time.time - lastTeleportTime < teleportCooldown)
        {
            return; // クールタイム中ならテレポートしない
        }
        if (currentskill == 1)
        {
                Vector3 teleportPosition = transform.position + transform.up * 15f;
                transform.position = teleportPosition;
                Vector3 scaletes = transform.localScale + new Vector3(3f, 3f, 3f);
                transform.localScale = scaletes;
                lastTeleportTime = Time.time; // テレポート時間を更新  
        } else if (currentskill == 2)
        {
            Vector3 teleportPosition = transform.position + transform.forward * 15f;
            transform.position = teleportPosition;
            int i = Random.Range(0, 5);
            if(i<3)
            {
                lastTeleportTime = Time.time; // テレポート時間を更新  
            }
            
            }else if (currentskill == 3)
            {
                RaycastTeleport();             
        }

    // テレポート時間を更新
    }

    //レイキャスト位置テレポート
    void RaycastTeleport()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition); // Rayを生成
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit,100f))
        {
            Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 1f);
            Vector3 teleportPosition = hit.point;
            transform.position = teleportPosition;
        }
    }
    
    // ファイヤーボールを放つ
void ShootFireball(float power)
    {
        
       
        // クールタイム中かチェック
        if (Time.time - lastFireballTime < fireballAnimationDuration)
        {
            return; // クールタイム中ならファイヤーボールを放たない
        }

        if(power == 1)
        {
            fireballAnimationDuration = 3f*castspeed;
            
        }
        else if(power == 2)
        {
            fireballAnimationDuration = 5f*castspeed;
        }
        else if(power == 3)
        {
            fireballAnimationDuration = 10f*castspeed;
        }


        // アニメーションを再生し、遅延後にファイヤーボールを放つ
        if (animator != null)
        {
            animator.speed = fireballAnimationDuration;
            Debug.Log($"再生時間は{fireballAnimationDuration}秒です。");
            animator.SetBool("IsCastingFireball", true);
            StartCoroutine(ResetAnimation(fireballAnimationDuration)); // 設定した時間後にアニメーションをリセット
        }
        
        StartCoroutine(DelayedFireball(fireballAnimationDuration)); // 設定した時間の遅延
        fireballAnimationStartTime = Time.time; // アニメーション開始時間を記録
        isCastingFireball = true; // 詠唱中フラグを立てる
        lastFireballTime = Time.time; // ファイヤーボール発射時間を更新
       
        
    }

    // アニメーションをリセットするコルーチン
    private IEnumerator ResetAnimation(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (animator != null)
        {
            animator.SetBool("IsCastingFireball", false);
        }
    }

        // 遅延後にファイヤーボールを放つコルーチン
    private IEnumerator DelayedFireball(float delay)
    {
        yield return new WaitForSeconds(delay);
        isCastingFireball = false; // 詠唱終了
        
        if(currentfireballpower == 1)
        {
            lastMageboostTime = Time.time;
            if(mageboostpower < 10)
            {  
                
                mageboost = true;
                mageboostpower++; 
                castspeed = startcastspeed - castspeedboost*mageboostpower;
                mageboostText.text = mageboostpower.ToString();
                Debug.Log(castspeed);
            }
        }
        else if(currentfireballpower == 2)
        {
            Debug.Log(castspeed);
        }
        else if(currentfireballpower == 3)
        {
            mageboost = false;
        }

        // ターゲットを取得
        Transform target = targetSystem.GetCurrentTarget();

        // ファイヤーボールのインスタンスを生成
        GameObject fireball = Instantiate(fireballPrefab, fireballSpawnPoint.position, Quaternion.identity);
        Fireball fireballScript = fireball.GetComponent<Fireball>();
        if (fireballScript != null)
        {
            fireballScript.Initialize(target,currentfireballpower);
        }
    }
    
    // クールタイムの表示を更新するメソッド
    
    void UpdateCooldownTexts()
    {
        castspeedText.text = castspeed.ToString("F2");
        float mageboostRemainingTime = mageboosttime - (Time.time - lastMageboostTime);
        if (mageboostRemainingTime > 0)
        {
            mageboosttimeText.text = mageboostRemainingTime.ToString("F1");
        }
        
        // 攻撃のクールタイム
        float attackRemainingTime = attackCooldown - (Time.time - lastAttackTime);
        if (attackRemainingTime > 0)
        {
            attackCooldownText.text = $"攻撃1クールタイム: {attackRemainingTime:F1}秒";
        }
        else
        {
            attackCooldownText.text = "攻撃1: 準備完了";
        }
        
        // 攻撃2のクールタイム
        float attack2RemainingTime = attack2Cooldown - (Time.time - lastAttack2Time);
        if (attack2RemainingTime > 0)
        {
            attack2CooldownText.text = $"攻撃2クールタイム: {attack2RemainingTime:F1}秒";
        }
        else
        {
            attack2CooldownText.text = "攻撃2: 準備完了";
        }
        
        // テレポートのクールタイム
        float teleportRemainingTime = teleportCooldown - (Time.time - lastTeleportTime);
        if (teleportRemainingTime > 0)
        {
            teleportCooldownText.text = $"テレポートクールタイム: {teleportRemainingTime:F1}秒";
        }
        else
        {
            teleportCooldownText.text = "テレポート: 準備完了";
        }
        
    }
    

    void changeSkill()
    {
        currentskill++;
        if (currentskill > 3)
        {
            currentskill = 1;
            skillText.text = "スキル1";
        }
        else if (currentskill == 2)
        {
            skillText.text = "スキル2";
        }
        else if (currentskill == 3)
        {
            skillText.text = "スキル3";
        }
    }
}
