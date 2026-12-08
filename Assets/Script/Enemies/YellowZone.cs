using UnityEngine;

[RequireComponent(typeof(Collider))]
public class YellowZone : MonoBehaviour
{
    [SerializeField] private EnemyManager _enemyManager;

    [Header("Creusage")]
    [SerializeField] private float _digDuration = 2f;
    [SerializeField] private Transform _exitPoint;      // optionnel
    [SerializeField] private GameObject _tunnelVisual;  // optionnel
    [SerializeField] private GameObject _tunnelVisualOut;

    private WaypointPath _openedDestination; // non vide = le tunnel est creusé

    public float DigDuration => _digDuration;
    public Transform ExitPoint => _exitPoint;
    public bool IsOpen => _openedDestination != null;

    // Appelé par l'ennemi lourd quand il a fini de creuser
    public void OpenTunnel(WaypointPath destination)
    {
        _openedDestination = destination;

        if (_tunnelVisual != null) _tunnelVisual.SetActive(true);
        if (_tunnelVisualOut != null) _tunnelVisualOut.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        WayPointFollower follower = other.GetComponentInParent<WayPointFollower>();
        if (follower == null || follower.IsDigging || follower.HasUsedZone(this)) return;

        // Tunnel déjà creusé : tous les ennemis l'empruntent
        if (IsOpen)
        {
            if (follower.CurrentPath != _openedDestination)
                follower.UseShortcut(this, _openedDestination);
            return;
        }

        // Tunnel pas encore creusé : seul l'ennemi lourd creuse
        if (!follower.CanDig) return;

        if (_enemyManager == null) { Debug.LogError("[YellowZone] Enemy Manager non assigné !", this); return; }

        WaypointPath destination = _enemyManager.GetShortcutPath(follower.ShortcutIndex);
        if (destination == null)
        {
            Debug.Log($"[YellowZone] Pas de Path : index {follower.ShortcutIndex}, la liste contient {_enemyManager.ShortcutCount} élément(s)", this);
            return;
        }

        follower.StartDigging(this, destination);
    }
}