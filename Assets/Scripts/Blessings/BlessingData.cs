using SpireOfElements.Core;
using UnityEngine;

namespace SpireOfElements.Blessings
{
    [CreateAssetMenu(fileName = "NewBlessing", menuName = "SpireOfElements/Blessing")]
    public class BlessingData : ScriptableObject
    {
        public string blessingName;
        [TextArea] public string description;
        public ElementType element;
        public BlessingRarity rarity;
        public float effectValue;
    }

    public enum BlessingRarity
    {
        Common,
        Rare,
        Legendary
    }
}
