using SpireOfElements.Core;
using UnityEngine;

namespace SpireOfElements.Enemies
{
    public class EnemyBase : MonoBehaviour
    {
        [SerializeField] private ElementType elementType;
        [SerializeField] private float maxHealth = 30f;
        [SerializeField] private float moveSpeed = 2f;

        private float currentHealth;

        public ElementType Element => elementType;
        public bool IsAlive => currentHealth > 0;

        void Awake()
        {
            currentHealth = maxHealth;
        }

        public void TakeDamage(float amount, ElementType attackElement)
        {
            float finalDamage = Combat.DamageCalculator.CalculateDamage(amount, attackElement, elementType);
            currentHealth = Mathf.Max(0, currentHealth - finalDamage);
            if (!IsAlive)
                OnDeath();
        }

        protected virtual void OnDeath()
        {
            Destroy(gameObject);
        }
    }
}
