using UnityEngine;


public class WaveEnemy : MonoBehaviour
{
    private EnemyManager _manager;
    private bool _notified;

    public void Init(EnemyManager manager)
    {
        _manager = manager;
    }

   
    public void NotifyDeath()
    {
        if (_notified || _manager == null) return;
        _notified = true;
        _manager.NotifyEnemyDied();
    }

    private void OnDestroy()
    {
        
        if (gameObject.scene.isLoaded)
            NotifyDeath();
    }
}