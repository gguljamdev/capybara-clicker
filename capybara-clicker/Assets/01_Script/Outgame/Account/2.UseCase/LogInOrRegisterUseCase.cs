using Cysharp.Threading.Tasks;

// 가입을 먼저 해 보고, 이미 가입된 이메일이면 로그인하는 유스케이스
public class LogInOrRegisterUseCase
{
    public async UniTask<AuthResult> Execute(string email, string password)
    {
        // 1. 입력한 글자로 계정을 만든다 (규칙에 맞지 않으면 여기서 막힌다)
        Account account = new Account(email, password);

        // 2. 처음 쓰는 이메일이면 가입과 로그인이 함께 끝난다
        AuthResult result = await AccountManager.Instance.Register(account);

        // 3. 이미 가입된 이메일이면 같은 계정으로 로그인한다
        if (result.FailReason == AuthFailReason.EmailAlreadyExists)
        {
            result = await AccountManager.Instance.LogIn(account);
        }

        return result;
    }
}
