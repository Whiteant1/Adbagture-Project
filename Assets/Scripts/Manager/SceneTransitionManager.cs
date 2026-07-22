using UnityEngine;
using UnityEngine.SceneManagement;
using Adbagture.Common;

namespace Adbagture.Manager
{
    public class SceneTransitionManager : Singleton<SceneTransitionManager>
    {
        [SerializeField] private string _gameSceneName = "GameScene";

        // MainScene의 Start 버튼 OnClick에 연결되는 진입점.
        public void LoadGameScene()
        {
            SceneManager.LoadScene(_gameSceneName);
        }
    }
}
