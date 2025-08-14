using UnityEngine;
using UnityEngine.UI;
using TMPro;



public class Fireball : MonoBehaviour
{
    [SerializeField] private float fireballSpeed = 10f; // ファイヤーボールの速度
    [SerializeField] public float damage = 50f; // ファイヤーボールのダメージ
    [SerializeField] private TextMeshProUGUI fireballdamage;
    private Transform target; // 追尾するターゲット
    private float lifetime = 5f; // ファイヤーボールの生存時間（秒）
    public PlayerAttack playerAttack;

    // ファイヤーボールの初期化
     public void Initialize(Transform target, float powerLevel)
    {
        this.target = target;
        // powerLevel に基づくダメージ設定
        switch (powerLevel)
        {
            case 1:
                damage = 50f;
                break;
            case 2:
                damage = 100f;
                break;
            case 3:
                damage = 500f;
                break;
            default:
                damage = 50f; // デフォルト値
                break;
        }
    }

    void Update()
    {
        
    
        

        // 生存時間を減少させ、時間が経過したら破壊
        lifetime -= Time.deltaTime;
        if (lifetime <= 0)
        {
            Destroy(gameObject);
            return;
        }

        // ターゲットがまだ存在する場合、追尾する
        if (target != null)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            transform.position += direction * fireballSpeed * Time.deltaTime;
            transform.rotation = Quaternion.LookRotation(direction);
        }
        else
        {
            // ターゲットがなくなった場合、直進する
            transform.position += transform.forward * fireballSpeed * Time.deltaTime;
        }
    }

    // 衝突判定
    void OnTriggerEnter(Collider other)
    {
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject); // 敵に当たったら破壊
            fireballdamage.text =damage.ToString();
        }
    }
}
