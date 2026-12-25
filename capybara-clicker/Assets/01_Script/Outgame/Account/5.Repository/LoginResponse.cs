using System;

// 가입과 로그인 응답의 본문 (필드 이름은 JSON 키와 같다)
[Serializable]
public class LoginResponse
{
    public string email;
    public string access_token;
}
