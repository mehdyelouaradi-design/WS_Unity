using UnityEngine;

[RequireComponent(typeof(Collider))]
public class YellowZone : MonoBehaviour
{
    [SerializeField] private EnemyManager _enemyManager;

    [Header("Path sur lequel se trouve cette zone")]
    [SerializeField] private WaypointPath _belongsTo;

    [Header("Destination (optionnel)")]
    [Tooltip("Vide = Path suivant dans la liste de l'EnemyManager")]
    [SerializeField] private WaypointPath _destinationOverride;

    [Header("Creusage")]
    [SerializeField] private float _digDuration = 2f;
    [SerializeField] private Transform _exitPoint;      // optionnel
    [SerializeField] private GameObject _tunnelVisual;  // optionnel

    public float DigDuration => _digDuration;
    public Transform ExitPoint => _exitPoint;

    public void OpenTunnel()
    {
        if (_tunnelVisual != null) _tunnelVisual.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        WayPointFollower follower = other.GetComponentInParent<WayPointFollower>();
        if (follower == null || !follower.CanDig || follower.IsDigging) return;

        // Ne réagit que si l'ennemi est sur le Path de cette zone
        if (follower.CurrentPath != _belongsTo) return;

        WaypointPath destination = _destinationOverride != null
            ? _destinationOverride
            : _enemyManager.GetNextPath(_belongsTo);

        if (destination == null) return; // plus de Path suivant

        follower.StartDigging(this, destination);
    }
}