//COUSIN Pierre
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

    [RequireComponent(typeof(WayPointFollower))]
    public class Enemy : MonoBehaviour
    {
        public RessourceType type;


        [SerializeField] private Enm_Data _enemyData;

        [Header("UI")]
        [SerializeField] private Image _healthBarImage;

        private float _currentHealthPoint = 0;
        
        private WayPointFollower _wayPointFollower;

        private void Awake()
        {
            _currentHealthPoint = _enemyData.Health;
            _wayPointFollower = GetComponent<WayPointFollower>();
            
            _wayPointFollower.SetEnemyData(_enemyData);
            
           UpdateHealthBarUI();
        }

        public void SetPath(WaypointPath waypointPath)
        {
            _wayPointFollower.SetPath(waypointPath);
        }

        public virtual void TakeDamage(float damage)
        {
        _currentHealthPoint -= damage;
            
            UpdateHealthBarUI();

            if (_currentHealthPoint <= 0)
            {

                Die();

            }
        }

        private void UpdateHealthBarUI()
        {
            _healthBarImage.fillAmount = _currentHealthPoint /_enemyData.Health;
        }

        private void Die()
        {

            Destroy(gameObject);
        }

}




