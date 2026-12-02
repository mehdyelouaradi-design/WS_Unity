using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserDamage : MonoBehaviour
{
    [SerializeField] private float damage = 1;
    [SerializeField] private float tickRate = 0.2f;

    private readonly HashSet<Enemy> _inLaser = new HashSet<Enemy>();
    private Coroutine _routine;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ennemis")) return;

        Enemy e = other.GetComponentInParent<Enemy>();
        if (e == null) return;

        _inLaser.Add(e);
        if (_routine == null)
            _routine = StartCoroutine(DamageRoutine());
    }

    private void OnTriggerExit(Collider other)
    {
        Enemy e = other.GetComponentInParent<Enemy>();
        if (e != null)
            _inLaser.Remove(e);
    }
   
    private IEnumerator DamageRoutine()
    {
        var wait = new WaitForSeconds(tickRate);

        while (true)
        {
            _inLaser.RemoveWhere(e => e == null);
            if (_inLaser.Count == 0) break;

            foreach (Enemy e in new List<Enemy>(_inLaser))
            {
                if (e != null)
                    e.TakeDamage(0.2f);
            }

            yield return wait;
        }
        _routine = null;
    }
}
