using SpireOfElements.Core;
using UnityEngine;

namespace SpireOfElements.Boss
{
    public class HollowBoss : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 500f;
        [SerializeField] private ElementType nullifiedElement;

        private float currentHealth;
        private int currentPhase = 1;

        public ElementType NullifiedElement => nullifiedElement;
        public int Phase => currentPhase;

        void Awake()
        {
            currentHealth = maxHealth;
            PickNullifiedElement();
        }

        public void TakeDamage(float amount, ElementType attackElement)
        {
            if (attackElement == nullifiedElement)
                return; // Nullified element deals no damage

            currentHealth = Mathf.Max(0, currentHealth - amount);
            CheckPhaseTransition();
        }

        private void CheckPhaseTransition()
        {
            float healthPercent = currentHealth / maxHealth;
            int newPhase = healthPercent switch
            {
                <= 0.25f => 3,
                <= 0.5f => 2,
                _ => 1
            };

            if (newPhase != currentPhase)
            {
                currentPhase = newPhase;
                PickNullifiedElement();
            }
        }

        private void PickNullifiedElement()
        {
            var elements = System.Enum.GetValues(typeof(ElementType));
            nullifiedElement = (ElementType)elements.GetValue(Random.Range(0, elements.Length));
        }
    }
}
