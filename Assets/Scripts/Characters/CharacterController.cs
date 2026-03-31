using SpireOfElements.Core;
using UnityEngine;

namespace SpireOfElements.Characters
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class CharacterController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private ElementType currentElement = ElementType.Fire;

        private Rigidbody2D rb;
        private Vector2 moveInput;

        public ElementType CurrentElement => currentElement;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        void Update()
        {
            moveInput.x = Input.GetAxisRaw("Horizontal");
            moveInput.y = Input.GetAxisRaw("Vertical");
        }

        void FixedUpdate()
        {
            rb.linearVelocity = moveInput.normalized * moveSpeed;
        }

        public void SwitchElement(ElementType element)
        {
            currentElement = element;
        }
    }
}
