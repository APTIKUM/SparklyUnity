using Assets.Scripts.App;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Prefabs
{
    public class BottomNavigationParentPanel : MonoBehaviour
    {
        public void GoToParentSettingScene()
            => SceneLoader.GoToParentSettingsScene();

        public void GoToParentStatsScene()
            => SceneLoader.GoToParentStatsScene();

        public void GoToParentTasksScene()
            => SceneLoader.GoToParentTasksScene();
    }
}
