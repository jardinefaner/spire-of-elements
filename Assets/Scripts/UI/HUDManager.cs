using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SpireOfElements.UI
{
    public class HUDManager : MonoBehaviour
    {
        [SerializeField] private Slider healthBar;
        [SerializeField] private TextMeshProUGUI floorText;
        [SerializeField] private TextMeshProUGUI elementText;

        public void UpdateHealth(float current, float max)
        {
            if (healthBar != null)
                healthBar.value = current / max;
        }

        public void UpdateFloor(int floor)
        {
            if (floorText != null)
                floorText.text = $"Floor {floor}";
        }

        public void UpdateElement(string elementName)
        {
            if (elementText != null)
                elementText.text = elementName;
        }
    }
}
