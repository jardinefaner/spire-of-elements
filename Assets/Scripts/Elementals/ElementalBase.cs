using SpireOfElements.Core;
using UnityEngine;

namespace SpireOfElements.Elementals
{
    public class ElementalBase : MonoBehaviour
    {
        [SerializeField] private ElementType elementType;
        [SerializeField] private float maxHealth = 50f;

        private float currentHealth;

        public ElementType Element => elementType;
        public float Health => currentHealth;
        public bool IsAlive => currentHealth > 0;

        void Awake()
        {
            currentHealth = maxHealth;
        }

        public void TakeDamage(float amount)
        {
            currentHealth = Mathf.Max(0, currentHealth - amount);
            if (!IsAlive)
                OnDeath();
        }

        protected virtual void OnDeath()
        {
            Destroy(gameObject);
        }
    }
}
