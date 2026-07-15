using System.Collections;
using UnityEngine;
using Adbagture.Item;

namespace Adbagture.Player
{
    public class PlayerBagBounce : MonoBehaviour
    {
        [SerializeField] private float _bounceDuration = 0.6f;
        [SerializeField] private float _bounceScale = 1.2f;
        [SerializeField] private AnimationCurve _bounceCurve = new AnimationCurve(
            new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

        private Vector3 _baseScale;
        private Coroutine _bounceCoroutine;

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        private void OnEnable()
        {
            InventoryManager.Instance.OnInventoryChanged += HandleInventoryChanged;
        }

        private void OnDisable()
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.OnInventoryChanged -= HandleInventoryChanged;
            }
        }

        private void HandleInventoryChanged()
        {
            if (_bounceCoroutine != null)
            {
                StopCoroutine(_bounceCoroutine);
            }

            _bounceCoroutine = StartCoroutine(PlayBounce());
        }

        private IEnumerator PlayBounce()
        {
            float elapsed = 0f;

            while (elapsed < _bounceDuration)
            {
                elapsed += Time.deltaTime;
                float bounceAmount = _bounceCurve.Evaluate(Mathf.Clamp01(elapsed / _bounceDuration));
                transform.localScale = _baseScale * (1f + (_bounceScale - 1f) * bounceAmount);
                yield return null;
            }

            transform.localScale = _baseScale;
            _bounceCoroutine = null;
        }
    }
}
