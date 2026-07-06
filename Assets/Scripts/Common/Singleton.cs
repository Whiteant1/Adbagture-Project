using UnityEngine;

namespace Adbagture.Common
{
    public abstract class Singleton<T> : MonoBehaviour where T : Component
    {
        private static T _instance;

        // 다른 매니저의 Awake보다 먼저 Instance에 접근하는 경우(오브젝트 간 Awake 실행 순서는 보장되지 않음)를 대비해
        // 아직 할당되지 않았으면 씬에서 직접 찾아 캐싱함
        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<T>();
                }

                return _instance;
            }
            private set => _instance = value;
        }

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this as T)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this as T;
        }
    }
}
