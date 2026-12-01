//Mehdy EL OUARADI
using UnityEngine;

public class MissileBullet : MonoBehaviour
{

    [HideInInspector] public Transform target;
    [SerializeField] private float BulletSpeed;
    private Bullet_Manager _Bullet_Manager;

    private void Start()
    {
        _Bullet_Manager = GetComponent<Bullet_Manager>();
    }
    void Update()
    {
        if (target != null)
            transform.position = Vector3.MoveTowards(transform.position, _Bullet_Manager.target.position, BulletSpeed * Time.deltaTime);
        else
        {
            print("détruits");
            Destroy(gameObject);
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag != "Ennemis") return;
        Destroy(gameObject);
    }
    
}

