using UnityEngine;

public class MissileBullet : MonoBehaviour
{

    [System.NonSerialized] public Transform target;
    private Tower TowerRef;
    [SerializeField] private float BulletSpeed;
    private void Start()
    {
        TowerRef = FindAnyObjectByType<Tower>();
    }
    void Update()
    {
        if (target != null)
            transform.position = Vector3.MoveTowards(transform.position, target.position, BulletSpeed * Time.deltaTime);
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

