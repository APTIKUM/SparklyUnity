using Assets.Scripts.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace Assets.Scripts.Services
{
    internal class ApiService : MonoBehaviour
    {
        public static ApiService Instance { get; private set;}

        //private const string BASE_URL = "http://89.111.162.74:8080/api/";
        private const string BASE_URL = "https://localhost:7136/api/";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            if (Instance == null)
            {
                var obj = new GameObject("ApiService");
                Instance = obj.AddComponent<ApiService>();
                DontDestroyOnLoad(obj);
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) 
            {
                Destroy(gameObject);
            }
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                var response = await RequestAsync("Ping", "GET", acceptHeader: "*/*");
                return response == "Pong";
            }
            catch
            {
                return false;
            }
        }

        public async Task<Kid> GetKidAsync(string kidId)
        {
            string json = await RequestAsync($"Kids/{kidId}", "GET");

            return JsonConvert.DeserializeObject<Kid>(json);
        }

        public async Task<Kid> UpdateKidAsync(string kidId, object dataUpdate) 
        {
            string json = await RequestAsync($"Kids/{kidId}", "PUT", dataUpdate);

            return JsonConvert.DeserializeObject<Kid>(json);
        }

        public async Task<bool> DeleteKidAsync(string kidId)
        {
            try
            {
                var response = await RequestAsync($"Kids/{kidId}", "DELETE", acceptHeader: "*/*");
                return string.IsNullOrEmpty(response);
            }
            catch
            {
                return false;
            }
        }

        private async Task<string> RequestAsync(string endpoint, string method, object data = null, string contentType = "application/json", string acceptHeader = "application/json")
        {
            var url = BASE_URL + endpoint;

            using UnityWebRequest request = new UnityWebRequest(url, method);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("accept", acceptHeader);

            if (data != null)
            {
                if (data is byte[] byteData)
                {
                    request.uploadHandler = new UploadHandlerRaw(byteData);
                }
                else if (data is string stringData)
                {
                    byte[] bodyRaw = Encoding.UTF8.GetBytes(stringData);
                    request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                }
                else
                {
                    string jsonData = JsonConvert.SerializeObject(data);
                    byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
                    request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                }
                request.SetRequestHeader("Content-Type", contentType);
            }

            var operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (request.result == UnityWebRequest.Result.Success)
            {
                return request.downloadHandler.text.Trim();
            }
            else
            {
                throw new Exception($"HTTP Error: {request.error} - {request.downloadHandler.text}");
            }
        }

        public async Task<Parent> GetParentAsync(int parentId)
        {
            string json = await RequestAsync($"Parents/{parentId}", "GET");

            return JsonConvert.DeserializeObject<Parent>(json);
        }

        public async Task<Parent> LoginParentAsync(string email, string password)
        {
            string json = await RequestAsync($"Parents/login?email={email}&password={password}", "POST");

            return JsonConvert.DeserializeObject<Parent>(json);
        }

        public async Task<Parent> RegisterParentAsync(string email, string password)
        {
            var registerData = new
            {
                email,
                password,
                name = ""
            };

            string json = await RequestAsync($"Parents", "POST", registerData);

            return JsonConvert.DeserializeObject<Parent>(json);
        }

        public async Task<Parent> UpdateParentAsync(int id, object dataUpdate)
        {
            string json =  await RequestAsync($"Parents/{id}", "PUT", dataUpdate);

            return JsonConvert.DeserializeObject<Parent>(json);
        }

        public async Task<List<Kid>> GetParentsKidsAsync(int id)
        {
            string json = await RequestAsync($"Parents/{id}/kids", "GET");

            if (!string.IsNullOrEmpty(json))
            {
                return JsonConvert.DeserializeObject<List<Kid>>(json);
            }

            return new List<Kid>();
        }

        public async Task<List<KidTask>> GetKidsTasksAsync(string kidId)
        {
            string json = await RequestAsync($"Kids/{kidId}/tasks", "GET");

            if (!string.IsNullOrEmpty(json))
            {
                return JsonConvert.DeserializeObject<List<KidTask>>(json);
            }

            return new ();
        }

        public async Task<KidTask> CreateKidTaskAsync(string kidId, object dataKidTasks)
        {
            var json = await RequestAsync($"KidTasks/{kidId}", "POST", dataKidTasks);

            return JsonConvert.DeserializeObject<KidTask>(json);
        }

        public async Task<KidTask> UpdateKidTaskAsync(int taskId, object dataUpdate)
        {
            var json = await RequestAsync($"KidTasks/{taskId}", "PUT", dataUpdate);

            return JsonConvert.DeserializeObject<KidTask>(json);
        }

        public async Task<KidTask> CompleteKidTaskAsync(int taskId, bool isSetCompleted, DateTime dateTime)
        {
            var json = await RequestAsync($"KidTasks/{taskId}/complete?isSetCompleted={isSetCompleted}&dateOnly={dateTime.Month}.{dateTime.Day}.{dateTime.Year}", "PUT");

            return JsonConvert.DeserializeObject<KidTask>(json);
        }

        public async Task<bool> DeleteKidTaskAsync(int taskId)
        {
            try
            {
                var response = await RequestAsync($"KidTasks/{taskId}", "DELETE", acceptHeader: "*/*");
                return string.IsNullOrEmpty(response);
            }
            catch
            {
                return false;
            }
        }

        public async void ChangePasswordAsync(int id, string currentPassword, string newPassword)
        {
            await RequestAsync($"Parents/{id}?currentPassword={currentPassword}&newPassword={newPassword}", "PATCH");
        }

        public async Task<Kid> CreateKidAsync(int parentId)
        {
            var json = await RequestAsync($"Kids/{parentId}", "POST");

            return JsonConvert.DeserializeObject<Kid>(json);
        }


    }
}