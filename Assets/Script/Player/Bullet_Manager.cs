//Mehdy EL OUARADI
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet_Manager : MonoBehaviour
{
    [HideInInspector] public Transform target;

    [SerializeField] private float _speed = 15f;
    [SerializeField] private float _explosionRadius = 0f;      
    [SerializeField] private float _maxExplosionRadius = 3f;   
    [SerializeField] private float explosionDuration = 0.2f;
    [SerializeField] private bool arc = false;
    [SerializeField] private float arcHeight = 3f;

    private bool _exploding;
    private float currentRadius;
    private readonly HashSet<Transform> _alreadyHit = new HashSet<Transform>();
    private Vector3 startPos;
    private Vector3 lastTargetPos;
    private float startDistance;
    private float progress;

    private void Start()
    {
        startPos = transform.position;

        if (target != null)
            lastTargetPos = target.position;
        if (arc)
            startDistance = GetArcLength();
        else
            startDistance = Vector3.Distance(startPos, lastTargetPos);
    }
    void Update()
    {
        if (_exploding) return;
        if (target != null)
        {
            lastTargetPos = target.position;
        }
        else if(!arc) 
        {
            Destroy(gameObject);
            return;
        }
        if (arc) MoveArc();

        else MoveStraight();
    }

    private void HitTarget()
    {
        if (_explosionRadius > 0f)
        {
            StartCoroutine(Explode());
        }
        else
            Destroy(gameObject);
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _exploding ? currentRadius : _explosionRadius);
    }
    IEnumerator Explode()
    {
        _exploding = true;
        float timer = 0f;

        while (timer < explosionDuration)
        {
            timer += Time.deltaTime;
            currentRadius = Mathf.Lerp(_explosionRadius, _maxExplosionRadius,
                                        timer / explosionDuration);

            Collider[] colliders = Physics.OverlapSphere(transform.position, currentRadius);
            foreach (Collider collider in colliders)
            {
                if (!collider.CompareTag("Ennemis")) continue;


                if (_alreadyHit.Add(collider.transform))
                    ApplyDamage(collider.transform, 25f);
            }

            yield return null; 
        }

        Destroy(gameObject);
    }
    private void ApplyDamage(Transform enemy, float damage)
    {
        Debug.Log(enemy.name + " prend " + damage + " degats");
    }
    private float GetArcLength()
    {
        const int steps = 20;
        float length = 0f;
        Vector3 StartPos = startPos;

        for (int i = 1; i <= steps; i++) 
        {
            float t = i / (float)steps;
            Vector3 pos = Vector3.Lerp(startPos, lastTargetPos, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * arcHeight ;

            length += Vector3.Distance(StartPos, pos);
            StartPos = pos;
        }



        return length;
    }
    private void MoveArc()
    {
        progress += _speed * Time.deltaTime / Mathf.Max(startDistance, 0.1f);
        float t = Mathf.Clamp01(progress);
        Vector3 pos = Vector3.Lerp(startPos, lastTargetPos, t);
        pos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;

        transform.position = pos;
        if (t >= 1f)
            HitTarget();
    }
    private void MoveStraight()
    {
        transform.LookAt(target);
        transform.position = Vector3.MoveTowards(
            transform.position, target.position, _speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
            HitTarget();
    }
}
