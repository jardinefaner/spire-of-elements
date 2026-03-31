using SpireOfElements.Core;
using UnityEngine;

namespace SpireOfElements.Combat
{
    public static class DamageCalculator
    {
        public static float CalculateDamage(float baseDamage, ElementType attackElement, ElementType defenseElement)
        {
            float multiplier = GetElementMultiplier(attackElement, defenseElement);
            return baseDamage * multiplier;
        }

        public static float GetElementMultiplier(ElementType attack, ElementType defense)
        {
            // Strong matchups deal 1.5x, weak deal 0.5x
            return (attack, defense) switch
            {
                (ElementType.Fire, ElementType.Ice) => 1.5f,
                (ElementType.Fire, ElementType.Water) => 0.5f,
                (ElementType.Water, ElementType.Fire) => 1.5f,
                (ElementType.Water, ElementType.Earth) => 0.5f,
                (ElementType.Earth, ElementType.Lightning) => 1.5f,
                (ElementType.Earth, ElementType.Water) => 0.5f,
                (ElementType.Air, ElementType.Earth) => 1.5f,
                (ElementType.Air, ElementType.Lightning) => 0.5f,
                (ElementType.Lightning, ElementType.Water) => 1.5f,
                (ElementType.Lightning, ElementType.Earth) => 0.5f,
                (ElementType.Ice, ElementType.Air) => 1.5f,
                (ElementType.Ice, ElementType.Fire) => 0.5f,
                _ => 1.0f
            };
        }
    }
}
