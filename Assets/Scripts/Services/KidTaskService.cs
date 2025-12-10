using Assets.Scripts.Models;
using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.Services
{
    public class KidTaskService : MonoBehaviour
    {
        public static KidTaskService Instance { get; private set; }

        public KidTask CurrentKidTask { get; set; }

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


        public async Task<KidTask> UpdateCurrentTaskAsync(object dataUpdate)
        {
            try
            {
                CurrentKidTask = await ApiService.Instance.UpdateKidTaskAsync(CurrentKidTask.Id, dataUpdate);
                return CurrentKidTask;

            }
            catch (Exception ex)
            {
                Debug.LogError($"Update failed: {ex.Message}");
                throw new Exception($"Update failed: {ex.Message}");
            }

        }

    }
}
