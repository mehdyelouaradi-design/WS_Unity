//Mehdy EL OUARADI
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet_Manager : MonoBehaviour
{
    [HideInInspector] public Transform target;

    [SerializeField] private float _speed = 15f;

    [Header("Explose Info")]
    [SerializeField] private float _explosionRadius = 0f;      
    [SerializeField] private float _maxExplosionRadius = 3f;   
    [SerializeField] private float explosionDuration = 0.2f;
    [SerializeField] private bool arc = false;
    [SerializeField] private float arcHeight = 3f;
    [SerializeField] private float explosionDamage;

    [Header("Laser Info")]
    [SerializeField] private float laserDuration = 2f;
    [SerializeField] private bool Laser = false;
    [SerializeField] private float laserWidth;
    [SerializeField]private float LaserSpeed;

    [HideInInspector] public float damage;
    private float RessourcesDrain;
    private float LaserRange;
    private SphereCollider towerRange;
    private float laserTimer;
    private float currentLength;
    private float lastTime;
    private bool _exploding;
    private float currentRadius;
    private readonly HashSet<Transform> _alreadyHit = new HashSet<Transform>();
    private Vector3 startPos;
    private Vector3 lastTargetPos;
    private float startDistance;
    private float progress;
    private Vector3 startScale;
    private RessourceManager ressourceManager;

    private Tower tower;

    private void Start()
    {
        ressourceManager = FindFirstObjectByType<RessourceManager>();
        tower = GetComponentInParent<Tower>();
        towerRange = GetComponentInParent<SphereCollider>();
        damage = tower._Damage;
        RessourcesDrain = tower._ressourcesDrain;
        if(Laser)
        {
            Vector3 s = towerRange.transform.lossyScale;
            LaserRange = towerRange.radius * Mathf.Max(s.x, s.y, s.z);

            transform.SetParent(null, true);
            startScale = new Vector3(laserWidth, 0f, laserWidth);
            transform.localScale = startScale;
            currentLength = 0f;
        }
        startScale = transform.localScale;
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
        else if(!arc && !Laser) 
        {
            Destroy(gameObject);
            return;
        }
        
        if (arc) MoveArc();

        else if (Laser)
            LaserWeapon();
        else
            MoveStraight();
    }

   
    private void HitTarget()
    {
        if (arc)
        {
            StartCoroutine(Explode());
        }
        
        else
        {
            ApplyDamage(target, damage);
            Destroy(gameObject);
        }
    }   
    private void OnDrawGizmos()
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
                if (target != null)
                if (target != null && !_alreadyHit.Contains(target))
                {
                    ApplyDamage(target.transform, damage);
                    _alreadyHit.Add(target.transform);
                }

                if (!_alreadyHit.Contains(collider.transform))
                    {
                        _alreadyHit.Add(collider.transform);
                        ApplyDamage(collider.transform, damage * explosionDamage);
                    }
            }

            yield return null; 
        }

        Destroy(gameObject);
    }
    private void ApplyDamage(Transform enemy, float damage)
    {
        Enemy e = enemy.GetComponent<Enemy>();
        if (e != null)
        {
            e.TakeDamage(Mathf.RoundToInt(damage));
            ressourceManager.Modify(e.type, RessourcesDrain);
        }
          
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
        transform.position = Vector3.MoveTowards(transform.position, target.position, _speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
            HitTarget();
    }
   
       private void LaserWeapon()
    {
        laserTimer += Time.deltaTime;
        bool ending = laserTimer >= laserDuration;

        float targetHit = ending ? 0f : LaserRange;
        currentLength = Mathf.MoveTowards(currentLength, targetHit, LaserSpeed * Time.deltaTime);

        if (ending && currentLength <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 LaserRot = lastTargetPos - startPos;
        LaserRot.y = 0f;
        if (LaserRot.sqrMagnitude < 0.0001f) return;
        LaserRot.Normalize();

        transform.rotation = Quaternion.LookRotation(LaserRot) * Quaternion.Euler(90f, 0f, 0f);
        transform.localScale = new Vector3(startScale.x, currentLength / 2f, startScale.z);
    }
}   
