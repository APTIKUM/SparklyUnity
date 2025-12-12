using Assets.Scripts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.Services
{
    public class KidService : MonoBehaviour
    {
        public static KidService Instance { get; set; }
        public Kid CurrentKid { get; set; }
        public bool IsAuthenticated => CurrentKid != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            if (Instance == null)
            {
                var obj = new GameObject("KidService");
                Instance = obj.AddComponent<KidService>();
                DontDestroyOnLoad(obj);

                //Instance.CurrentKid = ApiService.Instance.GetKidAsync("QNWAI").Result;

            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
        }

        public async Task<Kid> LoginAsync(string kidId)
        {
            try
            {
                //bool isConnected = await ApiService.Instance.TestConnectionAsync();
                //if (!isConnected)
                //{
                //    throw new Exception("Server is not available");
                //}

                CurrentKid = await ApiService.Instance.GetKidAsync(kidId);
                await LoadKidTasksToCurrentKidAsync();
                Debug.Log($"Kid Login success: {CurrentKid.Name} (ID: {CurrentKid.Id})");
                return CurrentKid;
            }
            catch (Exception ex)
            {
                CurrentKid = null;
                Debug.LogError($"Login failed: {ex.Message}");
                throw new Exception($"Login failed: {ex.Message}");
            }
        }

        public List<KidTask> GetCurrentKidTasksByDate(DateTime dateTime)
        {
            return Instance.CurrentKid.Tasks
                .Where(t => t.IsRepetitive
                            ? t.RepeatDays.Contains(dateTime.DayOfWeek) && t.TimeStart.Date <= dateTime.Date
                            : t.TimeStart.Date == dateTime.Date)
                .OrderBy(t => t.TimeStart.TimeOfDay)
                .ToList();
        }
        public void Logout()
        {
            CurrentKid = null;
            Debug.Log("Kid logged out");
        }

        public async Task<Kid> RefreshCurrentKidAsync()
        {
            if (!IsAuthenticated)
            {
                throw new Exception("No kid is currently authenticated");
            }

            try
            {
                
                CurrentKid = await ApiService.Instance.GetKidAsync(CurrentKid.Id);
                Debug.Log($"Kid data refreshed: {CurrentKid.Name}");
                await LoadKidTasksToCurrentKidAsync();
                return CurrentKid;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to refresh kid data: {ex.Message}");
                throw new Exception($"Failed to refresh kid data: {ex.Message}");
            }
        }

        public async Task<Kid> UpdateKidAsync(string kidId, object dataUpdate)
        {
            try
            {
                var updatedKid = await ApiService.Instance.UpdateKidAsync(kidId, dataUpdate);
                return updatedKid;

            }
            catch (Exception ex)
            {
                Debug.LogError($"Update failed: {ex.Message}");
                throw new Exception($"Update failed: {ex.Message}");
            }
        }

        public async Task<bool> DeleteKidAsync(string kidId)
        {
            try
            {
                return await ApiService.Instance.DeleteKidAsync(kidId);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Delete failed: {ex.Message}");
                return false;
            }
        }

        public async Task<Kid> UpdateCurrentKidAsync(object dataUpdate)
        {
            var updatedKid = await UpdateKidAsync(CurrentKid.Id, dataUpdate);

            if (updatedKid != null)
            {
                CurrentKid = updatedKid;
            }

            return updatedKid;
        }

        public async Task<List<KidTask>> GetKidTasksAsync(string kidId)
        {
            try
            {
                var tasks = await ApiService.Instance.GetKidsTasksAsync(kidId);

                return tasks;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Get Kids Tasks failed: {ex.Message}");
                throw new Exception($"Get Kids Tasks failed: {ex.Message}");
            }
        }

        public async Task<List<KidTask>> LoadKidTasksToKidAsync(Kid kid)
        {
            if (kid == null)
            {
                return null;
            }

            try
            {
                kid.Tasks = await GetKidTasksAsync(kid.Id);
                return kid.Tasks;
            }
            catch (Exception ex)
            {
                throw new Exception($"LoadKidTasksToKidAsync failed {ex.Message}");
            }
        }

        public async Task<List<KidTask>> LoadKidTasksToCurrentKidAsync()
        {
            return await LoadKidTasksToKidAsync(CurrentKid);
        }
    }
}