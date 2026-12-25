using Cysharp.Threading.Tasks;
using UnityEngine;

// API 서버에 가입과 로그인을 요청하는 인증 서비스
public class ServerAuthService : IAuthService
{
    private const long BadRequest = 400;
    private const long Unauthorized = 401;

    public async UniTask<AuthResult> LogIn(Account account)
    {
        ServerResponse response = await SendAsync("/auth/login", account);
        return response.StatusCode == Unauthorized
            ? new AuthResult(false, AuthFailReason.InvalidCredentials)
            : ReadResult(response);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        ServerResponse response = await SendAsync("/auth/register", account);
        return response.StatusCode == BadRequest
            ? new AuthResult(false, AuthFailReason.EmailAlreadyExists)
            : ReadResult(response);
    }

    public void LogOut()
    {
        // 토큰은 AccountManager가 들고 있다가 지운다. 서버에 남는 상태는 없다
    }

    private static UniTask<ServerResponse> SendAsync(string path, Account account)
    {
        string json = JsonUtility.ToJson(new AccountRequest(account.Email, account.Password));
        return ServerApi.PostAsync(path, json);
    }

    private static AuthResult ReadResult(ServerResponse response)
    {
        if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }

        LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response.Body);
        return new AuthResult(true, null, loginResponse.access_token);
    }
}
