using Cysharp.Threading.Tasks;

// 가입과 로그인, 로그아웃을 맡는 인증 서비스의 약속
public interface IAuthService
{
    // 계정으로 로그인한다. 계정이 맞지 않으면 실패 결과를 돌려준다
    UniTask<AuthResult> LogIn(Account account);

    // 새 계정을 가입시킨다. 이미 있는 이메일이면 실패 결과를 돌려준다
    UniTask<AuthResult> Register(Account account);

    void LogOut();
}
