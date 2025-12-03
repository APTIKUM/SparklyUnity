using Assets.Scripts.Models;
using System;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Services
{
    public class AuthKidService : MonoBehaviour
    {
        public static AuthKidService Instance { get; set; }
        public Kid CurrentKid { get; private set; }
        public bool IsAuthenticated => CurrentKid != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            if (Instance == null)
            {
                var obj = new GameObject("AuthKidService");
                Instance = obj.AddComponent<AuthKidService>();
                DontDestroyOnLoad(obj);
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
            return await UpdateKidAsync(CurrentKid.Id, dataUpdate);
        }
    }
}