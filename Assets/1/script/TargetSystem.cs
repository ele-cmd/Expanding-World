using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class TargetSystem : MonoBehaviour
{
    [SerializeField] private float targetRange = 10f; // ターゲット可能な範囲
    [SerializeField] private Transform player; // プレイヤーの位置
    [SerializeField] private TargetIndicator targetIndicator; // 追加

    private List<Transform> enemiesInRange = new List<Transform>();
    private Transform currentTarget;
    private int currentTargetIndex = -1;

    void Update()
    {
        // 範囲内の敵を常に更新
        UpdateEnemiesInRange();

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            // 次の敵をターゲット
            TargetNextEnemy();
        }

        // 現在のターゲットが存在する場合、視覚的なフィードバックを表示
        if (currentTarget != null)
        {
            // ここでターゲットの視覚効果を実装
            // 例：ターゲットの周りに円を描画
            Debug.DrawLine(player.position, currentTarget.position, Color.red);
        }
    }

    void UpdateEnemiesInRange()
    {
        Collider[] colliders = Physics.OverlapSphere(player.position, targetRange);
        enemiesInRange.Clear();

        foreach (Collider col in colliders)
        {
            if (col.CompareTag("Enemy"))
            {
                enemiesInRange.Add(col.transform);
            }
        }

        // 現在のターゲットが範囲外に出た場合、ターゲットを解除
        if (currentTarget != null && !enemiesInRange.Contains(currentTarget))
        {
            currentTarget = null;
            currentTargetIndex = -1;
            targetIndicator?.ShowMarkerOnTarget(null);
        }
    }

    void TargetNextEnemy()
    {
        if (enemiesInRange.Count == 0)
        {
            currentTarget = null;
            currentTargetIndex = -1;
            targetIndicator?.ShowMarkerOnTarget(null);
            return;
        }

        // インデックスを進める
        currentTargetIndex = (currentTargetIndex + 1) % enemiesInRange.Count;
        currentTarget = enemiesInRange[currentTargetIndex];
        
        // ターゲットマーカーを更新
        targetIndicator?.ShowMarkerOnTarget(currentTarget);
    }

    // 現在のターゲットを取得するためのパブリックメソッド
    public Transform GetCurrentTarget()
    {
        return currentTarget;
    }

    // デバッグ用の視覚化（必要に応じて）
    void OnDrawGizmos()
    {
        if (player != null)
        {
            // ターゲット可能範囲を表示
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(player.position, targetRange);
            
            // 現在のターゲットまでの線を表示
            if (currentTarget != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(player.position, currentTarget.position);
            }
        }
    }
}