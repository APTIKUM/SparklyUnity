using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace Assets.Scripts.App
{
    public static class SceneLoader
    {
        private static Stack<string> _route = new();

        public static void GoToKidLoginScene() => 
            GoToScene("KidLoginScene");
        public static void GoToParentFamilyScene() => 
            GoToScene("ParentFamilyScene");

        public static void GoToParentLoginScene() =>
            GoToScene("ParentLoginScene");

        public static void GoToParentRegisterScene() =>
            GoToScene("ParentRegisterScene");

        public static void GoToWelcomeScene() =>
            GoToScene("WelcomeScene");

        public static void GoToParentStatsScene() =>
            GoToScene("ParentStatsScene");

        public static void GoToParentTasksScene() =>
            GoToScene("ParentTasksScene");

        public static void GoToParentSettingsScene() =>
            GoToScene("ParentSettingsScene");

        public static void GoToParentProfileScene() =>
            GoToScene("ParentProfileScene");

        public static void GoToKidProfileScene() =>
            GoToScene("KidProfileScene");

        public static void GoToKidTasksScene() =>
            GoToScene("KidTasksScene");
        public static void GoToKidSettingsScene() =>
            GoToScene("KidSettingsScene");

        public static void GoToKidGamesScene() =>
                GoToScene("KidGamesScene");
        public static void GoToMemoryGame() =>
                GoToScene("MemoryGame");

        public static void GoToScene(string sceneName)
        {
            _route.Push(sceneName);
            SceneManager.LoadScene(sceneName);
            Debug.Log($"Go to {sceneName} scene");
        }

        public static void GoBack()
        {
            
            if(_route.TryPop(out var popScene))
            {
                SceneManager.UnloadSceneAsync(popScene);
            }

            if (_route.TryPeek(out var sceneName))
            {
                SceneManager.LoadScene(sceneName);
                Debug.Log($"Go to {sceneName} scene");
            }
            else
            {
                Debug.Log($"Error no scene! redirect to WelcomePage!");
                GoToWelcomeScene();
            }
        }
    }
}