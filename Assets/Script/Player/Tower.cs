//Mehdy EL OUARADI
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;


public class Tower : MonoBehaviour
{
    [SerializeField] private TowerData _towerData;
    [SerializeField] private GameObject _bullet;
    [SerializeField] private Transform _TowerMuzzle;
    [SerializeField] private bool currencyTower;
    
    private Coroutine shootRoutine;
    private List<Transform> _enemies = new List<Transform>();
    private Transform target;
    private Upgrade_Tower upgradeTower;
    private GameObject selectedTower;

    [Header("Tower Stats")]
    [HideInInspector] public int _TowerCost;
    [HideInInspector] public SphereCollider Range;
    [HideInInspector] public float _fireRate;
    [HideInInspector] public float _Damage;
    [HideInInspector] public float _range;

    void Start()
    {
        upgradeTower = GetComponent<Upgrade_Tower>();
        _fireRate = _towerData.FireRate;
        _range = _towerData.Range;
        _Damage = _towerData.Damage;
        _TowerCost = _towerData.TowerCost;
        if (!currencyTower) 
        { 
            Range = GetComponent<SphereCollider>();
            Range.radius = _range;
        }
    }


    void Update()
    {
        
    }
    public void OnTriggerEnter(Collider other)
    {
        if (currencyTower) return;
            if (other.gameObject.tag != "Ennemis") return;
        if (!_enemies.Contains(other.transform))
            _enemies.Add(other.transform);
        if(shootRoutine == null)
            shootRoutine = StartCoroutine(Shoot());
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Ennemis")) return;
        _enemies.Remove(other.transform);
    }
    private Transform GetFirstEnemy()
{
    Transform best = null;
    int bestIndex = -1;
    float bestDist = float.MaxValue;

    foreach (Transform t in _enemies)
    {
        if (t == null) continue;

        WayPointFollower f = t.GetComponentInParent<WayPointFollower>();
        if (f == null) continue;

        float dist = f.DistanceToNextWaypoint();

        if (f.NextWayPointIndex > bestIndex ||
            (f.NextWayPointIndex == bestIndex && dist < bestDist))
        {
            bestIndex = f.NextWayPointIndex;
            bestDist = dist;
            best = t;
        }
    }
    return best;
}
    IEnumerator Shoot()
    {
        if (currencyTower)
            yield break;
        while (_enemies.Count > 0)
        {
            _enemies.RemoveAll(e => e == null);

            if (_enemies.Count == 0)
                break;

            target = GetFirstEnemy();
            if (target == null) break;

            
            GameObject b = Instantiate(_bullet, _TowerMuzzle.position, Quaternion.identity, gameObject.transform);
            b.GetComponent<Bullet_Manager>().target = target;

            yield return new WaitForSeconds(_fireRate);
        }
        shootRoutine = null;
        target = null;
    }
    public void ApplyUpgradeDefenseStats(UpgradeData up)
    {
        Range.radius = up.range;
        _Damage = up.damage;
        _fireRate = up.fireRate;

        print(gameObject.name + " " + _Damage);
        
    }
}