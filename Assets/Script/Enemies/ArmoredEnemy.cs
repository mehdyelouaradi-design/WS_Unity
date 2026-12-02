using UnityEngine;



    public class ArmoredEnemy : Enemy
    {
        [Header("Armor")]
        [SerializeField][Range(0.1f, 0.75f)] private float _armorPercentage;

        public override void TakeDamage(float damage)
        {
            damage = Mathf.FloorToInt(damage * _armorPercentage);
            
            base.TakeDamage(damage);
        }
    }

