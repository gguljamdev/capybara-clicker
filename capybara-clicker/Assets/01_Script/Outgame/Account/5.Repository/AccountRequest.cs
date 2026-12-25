using System;

// 가입과 로그인 요청의 본문 (필드 이름은 JSON 키와 같다)
[Serializable]
public class AccountRequest
{
    public string email;
    public string password;

    public AccountRequest(string email, string password)
    {
        this.email = email;
        this.password = password;
    }
}
