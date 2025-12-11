using Assets.Scripts.App;
using UnityEngine;


namespace Assets.Scripts.Prefabs
{
    public class BottomNavigationKidPanel : MonoBehaviour
    {
        public void GoToKidTasksScene()
            => SceneLoader.GoToKidTasksScene();
        public void GoToKidGamesScene()
            => SceneLoader.GoToKidGamesScene();

        public void GoToKidSettingsScene()
            => SceneLoader.GoToKidSettingsScene();
    }
}
