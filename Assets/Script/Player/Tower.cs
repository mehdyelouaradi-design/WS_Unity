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

    private float _fireRate;
    private float _Damage;
    private float _range;
    private Coroutine shootRoutine;
    private List<Transform> _enemies = new List<Transform>();
    private Transform target;

    void Start()
    {
        _fireRate = _towerData.FireRate;
        _range = _towerData.Range;
        _Damage = _towerData.Damage;
    }


    void Update()
    {
        if (target == null) return;

        Vector3 rot = target.position - transform.position;
        rot.y = 0f; 

        if (rot != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(rot);
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag != "Ennemis") return;
        _enemies.Add(other.transform);
        if(shootRoutine == null) 
            StartCoroutine(Shoot());
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Ennemis")) return;

        _enemies.Remove(other.transform);
    }
    IEnumerator Shoot()
    {
        while (_enemies.Count > 0)
        {
            _enemies.RemoveAll(e => e == null);
            target = _enemies[0];

            if (target == null)
            {
                shootRoutine = null;
                yield break;
            }
            GameObject b = Instantiate(_bullet, _TowerMuzzle.position, Quaternion.identity);
            b.GetComponent<Bullet_Manager>().target = target;
            print(target.name);
            yield return new WaitForSeconds(_fireRate);
            _enemies.RemoveAll(e => e == null); 
        }
    }
}