using UnityEngine;

public class TargetIndicator : MonoBehaviour
{
    [SerializeField] private GameObject targetMarker; // ターゲットマーカーのプレハブ
    private GameObject currentMarker;

    public void ShowMarkerOnTarget(Transform target)
    {
        if (currentMarker != null)
        {
            Destroy(currentMarker);
        }

        if (target != null)
        {
            currentMarker = Instantiate(targetMarker, target.position, Quaternion.identity);
            currentMarker.transform.SetParent(target);
        }
    }
}
