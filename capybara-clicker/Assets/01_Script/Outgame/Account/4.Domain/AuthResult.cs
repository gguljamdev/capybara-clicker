// 가입이나 로그인의 결과. 실패하면 이유를, 성공하면 토큰을 담는다
public class AuthResult
{
    public bool IsSuccess { get; }
    public AuthFailReason? FailReason { get; }
    public string AccessToken { get; }

    public AuthResult(bool isSuccess, AuthFailReason? failReason, string accessToken = null)
    {
        IsSuccess = isSuccess;
        FailReason = failReason;
        AccessToken = accessToken;
    }
}
