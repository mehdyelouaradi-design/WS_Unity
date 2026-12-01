//Mehdy EL OUARADI
using UnityEngine;

public class Bullet_Manager : MonoBehaviour
{
    [HideInInspector] public Transform target;

    [SerializeField] private float _speed = 15f;
    [SerializeField] private float _explosionRadius = 0f;        
    //[SerializeField] private float _splashMultiplier = 0.5f;
    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.LookAt(target);
        transform.position = Vector3.MoveTowards(
            transform.position, target.position, _speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
            HitTarget();
    }

    private void HitTarget()
    {
        print("touché");

        if (_explosionRadius > 0f)
        {
            Explode();
        }

        Destroy(gameObject);
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _explosionRadius);
    }
    public void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, _explosionRadius);
        foreach (Collider collider in colliders)
        {
            if (collider.CompareTag("Ennemis") || collider.transform == target)
                print("explosion");
        }
    }
    private void ApplyDamage(Transform enemy, float damage)
    {
        Debug.Log(enemy.name + " prend " + damage + " dégâts");
    }
}
