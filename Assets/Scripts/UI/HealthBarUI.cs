using UnityEngine;
using UnityEngine.UI;
using Adbagture.Common;

namespace Adbagture.UI
{
    public class HealthBarUI : MonoBehaviour
    {
        [SerializeField] private Image _fillImage;

        private Transform _target;
        private IHealthProvider _healthProvider;
        [SerializeField]private Vector3 _offset;

        public static HealthBarUI Create(HealthBarUI prefab, Transform canvasParent, Transform target, IHealthProvider healthProvider, Vector3 offset)
        {
            HealthBarUI instance = Instantiate(prefab, canvasParent);
            instance._target = target;
            instance._healthProvider = healthProvider;
            instance._offset = offset;
            return instance;
        }

        private void LateUpdate()
        {
            // 타겟(Player/Enemy)이 파괴되면 체력바도 함께 정리
            if (_target == null)
            {
                Destroy(gameObject);
                return;
            }

            transform.position = _target.position + _offset;
            _fillImage.fillAmount = _healthProvider.CurrentHealth / _healthProvider.MaxHealth;
        }
    }
}
