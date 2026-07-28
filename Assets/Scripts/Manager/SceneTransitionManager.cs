using UnityEngine;
using UnityEngine.SceneManagement;
using Adbagture.Common;

namespace Adbagture.Manager
{
    public class SceneTransitionManager : Singleton<SceneTransitionManager>
    {
        [SerializeField] private string _gameSceneName = "GameScene";
        [SerializeField] private string _mainSceneName = "MainScene";

        // MainScene의 Start 버튼 OnClick에 연결되는 진입점.
        public void LoadGameScene()
        {
            SceneManager.LoadScene(_gameSceneName);
        }

        // Panel_GameClear의 "메인 메뉴로" 버튼 OnClick에 연결되는 진입점.
        // 게임 클리어 시 DungeonGenerator가 Time.timeScale을 0으로 내려두므로 씬 전환 전에 복원해야
        // MainScene에서도 정상 속도로 동작함.
        public void LoadMainScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(_mainSceneName);
        }
    }
}
