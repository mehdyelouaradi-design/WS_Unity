//Mehdy EL OUARADI
using UnityEngine;

public class AOEBullet : MonoBehaviour
{
    [SerializeField] private float BulletSpeed;
    [SerializeField] private float explosionRadius = 0f;
    private Bullet_Manager _Bullet_Manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _Bullet_Manager = GetComponent<Bullet_Manager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach(Collider collider in colliders)
        {
            if(collider.tag == "Ennemis")
                print(collider.gameObject.name);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
