using Assets.Scripts.Models;
using System;
using System.Threading.Tasks;
using Unity.VisualScripting;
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

        public async Task<bool> DeleteTaskAsync(KidTask task)
        {
            return await ApiService.Instance.DeleteKidTaskAsync(task.Id);
        }
        public async Task<bool> DeleteCurrentTaskAsync()
        {
            return await DeleteTaskAsync(CurrentKidTask);
        }

        
        public async Task<KidTask> CompleteTaskAsync(KidTask task, bool isSetComplete, DateTime date)
        {
            return await ApiService.Instance.CompleteKidTaskAsync(task.Id, isSetComplete, date);
        }


        public async Task<KidTask> CompleteCurrentTaskAsync(bool isSetComplete, DateTime date)
        {
            return await ApiService.Instance.CompleteKidTaskAsync(CurrentKidTask.Id, isSetComplete, date);
        }

        public async Task<KidTask> CreateTaskAsync(string kidId, object dataCreate)
        {
            try
            {
                return await ApiService.Instance.CreateKidTaskAsync(kidId, dataCreate);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Create failed: {ex.Message}");
                throw new Exception($"Create failed: {ex.Message}");
            }
        }

    }
}
