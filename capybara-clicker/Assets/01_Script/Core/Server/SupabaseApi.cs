using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Supabase;
using Supabase.Postgrest.Models;
using UnityEngine;

// 기획 테이블을 Supabase에서 직접 읽는 정적 클래스 (읽기만 하고, 유저 데이터는 ServerApi로 다룬다)
public static class SupabaseApi
{
    private const string ConfigPath = "SupabaseConfig";

    private static Client _client;

    // T와 이어진 테이블의 모든 행을 읽는다
    public static async UniTask<List<T>> GetAllAsync<T>() where T : BaseModel, new()
    {
        _client ??= CreateClient();

        var response = await _client.From<T>().Get();
        return response.Models;
    }

    private static Client CreateClient()
    {
        // 주소와 키는 코드에 적지 않고 설정 에셋에서 읽는다
        SupabaseConfig config = Resources.Load<SupabaseConfig>(ConfigPath);
        if (config == null)
        {
            throw new InvalidOperationException($"Assets/Resources/{ConfigPath}.asset이 없습니다. README의 실행 방법을 확인하세요.");
        }

        return new Client(config.Url, config.PublishableKey);
    }
}
