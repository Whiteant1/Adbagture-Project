using UnityEngine;

namespace Adbagture.Room
{
    [RequireComponent(typeof(Collider2D))]
    public class Door : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField, Range(0f, 1f)] private float _openAlpha = 0.3f;
        [SerializeField] private Transform _floorPatch;

        private Collider2D _collider;
        private float _closedAlpha = 1f;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();

            if (_spriteRenderer != null)
            {
                _closedAlpha = _spriteRenderer.color.a;
            }

            // 동서 연결 문은 90도 회전 배치되는데, 바닥 타일은 방향성이 없어 항상 정방향(정사각형)으로 보여야 함.
            // 문 루트가 X/Y 비대칭 스케일(4x1)을 갖고 있어 RoomController.FloorVisual처럼 회전만 되돌리면
            // 회전-스케일 합성 순서 때문에 결과가 찌그러짐(예: 4x4가 1x16으로 뒤틀림) - 부모가 90도 회전된
            // 경우 로컬 스케일의 x/y를 맞바꿔 보정한 뒤 회전을 되돌려야 원래 의도한 정사각형 결과가 나옴.
            if (_floorPatch != null)
            {
                bool isRotated90 = !Mathf.Approximately(Mathf.DeltaAngle(0f, transform.eulerAngles.z), 0f);
                if (isRotated90)
                {
                    Vector3 scale = _floorPatch.localScale;
                    _floorPatch.localScale = new Vector3(scale.y, scale.x, scale.z);
                }

                _floorPatch.rotation = Quaternion.identity;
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
