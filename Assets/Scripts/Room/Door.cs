using UnityEngine;

namespace Adbagture.Room
{
    [RequireComponent(typeof(Collider2D))]
    public class Door : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;

        private Collider2D _collider;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
        }

        public void Open()
        {
            _collider.enabled = false;

            if (_spriteRenderer != null)
            {
                _spriteRenderer.enabled = false;
            }
        }

        public void Close()
        {
            _collider.enabled = true;

            if (_spriteRenderer != null)
            {
                _spriteRenderer.enabled = true;
            }
        }
    }
}
