using System;

// GET /time 응답을 담는 클래스 (필드 이름은 JSON 키와 같다)
[Serializable]
public class ServerTime
{
    public string now;
}
