using Assets.Scripts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

namespace Assets.Scripts.Services
{
    public class AuthParentService : MonoBehaviour
    {
        public static AuthParentService Instance { get; set; }
        public Parent CurrentParent { get; private set; }
        public bool IsAuthenticated => CurrentParent != null;
        public List<Kid> Kids { get; private set; }
        public Kid SelectedKid {get; set;}

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static async Task Initialize()
        {
            if (Instance == null)
            {
                var obj = new GameObject("AuthParentService");
                Instance = obj.AddComponent<AuthParentService>();
                DontDestroyOnLoad(obj);

                Instance.CurrentParent = await ApiService.Instance.GetParentAsync(4);

                await Instance.LoadKidsAsync();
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

        public async Task<Parent> RegisterParent(string email, string password)
        {
            try
            {
                CurrentParent = await ApiService.Instance.RegisterParentAsync(email, password);

                Debug.Log($"Parent login success: {CurrentParent.Name} (ID: {CurrentParent.Id})");
                return CurrentParent;
            }
            catch (Exception ex)
            {
                CurrentParent = null;
                Debug.LogError($"Login failed: {ex.Message}");
                throw new Exception($"Login failed: {ex.Message}");
            }
        }

        public async Task<Parent> LoginAsync(string email, string password)
        {
            try
            {
                CurrentParent = await ApiService.Instance.LoginParentAsync(email, password);
                Debug.Log($"Parent login success: {CurrentParent.Name} (ID: {CurrentParent.Id})");
                await LoadKidsAsync();
                return CurrentParent;
            }
            catch (Exception ex)
            {
                CurrentParent = null;
                Debug.LogError($"Login failed: {ex.Message}");
                throw new Exception($"Login failed: {ex.Message}");
            }
        }


        public void Logout()
        {
            CurrentParent = null;
            Debug.Log("Parent logged out");
        }


        public async Task<Parent> UpdateCurrentParent(object dataUpdate)
        {
            try
            {
                CurrentParent = await ApiService.Instance.UpdateParentAsync(CurrentParent.Id, dataUpdate);
                return CurrentParent;

            }
            catch (Exception ex)
            {
                Debug.LogError($"Update failed: {ex.Message}");
                throw new Exception($"Update failed: {ex.Message}");
            }

        }

        public async Task<List<Kid>> LoadKidsAsync()
        {
            try
            {
                Kids = await ApiService.Instance.GetParentsKidsAsync(CurrentParent.Id);

                return Kids;
            }
            catch(Exception ex)
            {
                Debug.LogError($"Load kids failed: {ex.Message}");
                throw new Exception($"Load kids failed: {ex.Message}");
            }
        }

        public async Task<Parent> RefreshCurrentParentAsync()
        {
            if (!IsAuthenticated)
            {
                throw new Exception("No parent is currently authenticated");
            }

            try
            {
                CurrentParent = await ApiService.Instance.GetParentAsync(CurrentParent.Id);
                Debug.Log($"parent data refreshed: {CurrentParent.Name}");
                await LoadKidsAsync();
                return CurrentParent;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to refresh parent data: {ex.Message}");
                throw new Exception($"Failed to refresh parent data: {ex.Message}");
            }
        }

        public async Task<Kid> CreateKidAsync()
        {
            try
            {
                var newKid = await ApiService.Instance.CreateKidAsync(CurrentParent.Id);
                Kids.Add(newKid);

                return newKid;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to create kid: {ex.Message}");
                throw new Exception($"Failed to create kid: {ex.Message}");
            }
        }

        public async Task<bool> DeleteSelectedKidAsync()
        {
            if (await AuthKidService.Instance.DeleteKidAsync(SelectedKid.Id))
            {
                Kids.Remove(SelectedKid);
                SelectedKid = null;
                return true;
            }

            return false;
        }

        public async Task<Kid> UpdateSelectedKid(object dataUpdate)
        {
            SelectedKid = await AuthKidService.Instance.UpdateKidAsync(SelectedKid.Id, dataUpdate);

            int index = Kids.FindIndex(k => k.Id == SelectedKid.Id);
            if (index >= 0)
            {
                Kids[index] = SelectedKid;
            }

            return SelectedKid;
        }


    }
}