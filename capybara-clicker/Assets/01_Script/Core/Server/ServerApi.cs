using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 게임 API 서버에 요청을 보내고 상태 코드와 본문을 돌려주는 정적 클래스
public static class ServerApi
{
    // 로컬에서 켠 API 서버의 주소
    private const string BaseUrl = "http://127.0.0.1:8000";

    public static UniTask<ServerResponse> GetAsync(string path, string token = null)
    {
        return SendAsync(UnityWebRequest.Get(BaseUrl + path), path, token);
    }

    public static UniTask<ServerResponse> PostAsync(string path, string json, string token = null)
    {
        return SendAsync(UnityWebRequest.Post(BaseUrl + path, json, "application/json"), path, token);
    }

    private static async UniTask<ServerResponse> SendAsync(UnityWebRequest request, string path, string token)
    {
        using (request)
        {
            // 1. 로그인한 뒤의 요청에는 누구의 요청인지 알 수 있게 토큰을 싣는다
            if (!string.IsNullOrEmpty(token))
            {
                request.SetRequestHeader("Authorization", "Bearer " + token);
            }

            // 2. 요청을 보내고 응답을 기다린다. 실패해도 상태 코드로 판단할 수 있게 응답을 그대로 돌려준다
            try
            {
                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"서버 요청에 실패했습니다: {path}, {exception.Message}");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }
}
