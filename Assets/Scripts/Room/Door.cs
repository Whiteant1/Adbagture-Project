using UnityEngine;

namespace Adbagture.Room
{
    [RequireComponent(typeof(Collider2D))]
    public class Door : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField, Range(0f, 1f)] private float _openAlpha = 0.3f;

        private Collider2D _collider;
        private float _closedAlpha = 1f;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();

            if (_spriteRenderer != null)
            {
                _closedAlpha = _spriteRenderer.color.a;
            }

            // 문은 항상 열린 상태(통과 가능)로 시작하고, RoomController가 입장 시 Close()를 호출함
            Open();
        }

        public void Open()
        {
            _collider.enabled = false;
            SetAlpha(_openAlpha);
        }

        public void Close()
        {
            _collider.enabled = true;
            SetAlpha(_closedAlpha);
        }

        private void SetAlpha(float alpha)
        {
            if (_spriteRenderer == null)
            {
                return;
            }

            Color color = _spriteRenderer.color;
            color.a = alpha;
            _spriteRenderer.color = color;
        }
    }
}
