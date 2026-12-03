using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserDamage : MonoBehaviour
{
    [SerializeField] private float tickRate = 0.2f;

    private readonly HashSet<Enemy> _inLaser = new HashSet<Enemy>();
    private Coroutine routine;

    private Bullet_Manager bullet;
    private float damage;

    private void Start()
    {
        bullet = GetComponentInParent<Bullet_Manager>();
        damage = bullet.damage;
    }
    private void OnTriggerEnter(Collider other)
    {

        if (!other.CompareTag("Ennemis")) return;

        Enemy e = other.GetComponentInParent<Enemy>();
        if (e == null) return;

        _inLaser.Add(e);
        if (routine == null)
            routine = StartCoroutine(DamageRoutine());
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
                    e.TakeDamage(damage);
            }

            yield return wait;
        }
        routine = null;
    }
}
