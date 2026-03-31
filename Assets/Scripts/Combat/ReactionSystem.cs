using SpireOfElements.Core;
using UnityEngine;

namespace SpireOfElements.Combat
{
    public enum ReactionType
    {
        None,
        Steam,      // Fire + Water
        Mud,        // Water + Earth
        Storm,      // Air + Lightning
        Freeze,     // Water + Ice
        Eruption,   // Fire + Earth
        Shatter     // Ice + Lightning
    }

    public static class ReactionSystem
    {
        public static ReactionType GetReaction(ElementType a, ElementType b)
        {
            // Normalize order so (A,B) == (B,A)
            if (a > b) (a, b) = (b, a);

            return (a, b) switch
            {
                (ElementType.Fire, ElementType.Water) => ReactionType.Steam,
                (ElementType.Water, ElementType.Earth) => ReactionType.Mud,
                (ElementType.Air, ElementType.Lightning) => ReactionType.Storm,
                (ElementType.Water, ElementType.Ice) => ReactionType.Freeze,
                (ElementType.Fire, ElementType.Earth) => ReactionType.Eruption,
                (ElementType.Lightning, ElementType.Ice) => ReactionType.Shatter,
                _ => ReactionType.None
            };
        }
    }
}
