using Assets.Scripts.Models;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.Services
{
    public class KidTaskService : MonoBehaviour
    {
        public static KidTaskService Instance { get; private set; }

        public KidTask CurrentKidTask { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            if (Instance == null)
            {
                var obj = new GameObject("KidTaskService");
                Instance = obj.AddComponent<KidTaskService>();
                DontDestroyOnLoad(obj);
            }
        }

    }
}
