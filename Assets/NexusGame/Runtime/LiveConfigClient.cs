using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace NexusGame.Runtime
{
    public sealed class LiveConfigClient : MonoBehaviour
    {
        [SerializeField] private string baseUrl="http://127.0.0.1:8080";
        [SerializeField] private bool enabledForLocalDemo=false;
        [System.Serializable] private class ConfigDto { public int version; public bool telemetryEnabled; }
        public int Version {get;private set;}
        public bool TelemetryEnabled {get;private set;}
        private IEnumerator Start()
        {
            if(!enabledForLocalDemo)yield break;
            using(var request=UnityWebRequest.Get(baseUrl.TrimEnd('/')+"/api/config"))
            {
                request.timeout=5; yield return request.SendWebRequest();
                if(request.result!=UnityWebRequest.Result.Success){Debug.LogWarning("NexusGame config unavailable; defaults retained");yield break;}
                ConfigDto dto;
                try{dto=JsonUtility.FromJson<ConfigDto>(request.downloadHandler.text);}catch(System.Exception){yield break;}
                if(dto!=null&&dto.version>=1){Version=dto.version;TelemetryEnabled=dto.telemetryEnabled;}
            }
        }
    }
}
