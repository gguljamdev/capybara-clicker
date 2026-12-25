using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// 가입과 로그인을 인증 서비스에 맡기고, 로그인한 계정의 이메일과 토큰을 들고 있는 매니저
public class AccountManager : SingletonBehaviour<AccountManager>
{
    private const string LoginSceneName = "LoginScene";

    // 가입과 로그인을 맡는 인증 서비스 (서버인지 로컬인지는 몰라도 된다)
    private IAuthService _authService;

    // 로그인한 계정의 이메일과 토큰. 로그인 전에는 null이다
    public string Email { get; private set; }
    public string AccessToken { get; private set; }

    public static bool IsLoggedIn => Instance != null && Instance.Email != null;

    protected override void Awake()
    {
        base.Awake();

        // 씬을 넘어가도 로그인한 계정이 남도록 파괴하지 않는다
        DontDestroyOnLoad(gameObject);

        // 로컬에서만 돌릴 때는 LocalAuthService로 바꾼다
        _authService = new ServerAuthService();
    }

    // 로그인하지 않고 게임 씬을 바로 열었으면 로그인 씬으로 돌려보내고 false를 돌려준다
    public static bool EnsureLoggedIn()
    {
        if (IsLoggedIn)
        {
            return true;
        }

        Debug.LogWarning("로그인한 계정이 없어 로그인 씬을 엽니다.");
        SceneManager.LoadScene(LoginSceneName);
        return false;
    }

    public async UniTask<AuthResult> LogIn(Account account)
    {
        AuthResult result = await _authService.LogIn(account);
        KeepSession(account, result);
        return result;
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        AuthResult result = await _authService.Register(account);
        KeepSession(account, result);
        return result;
    }

    public void LogOut()
    {
        _authService.LogOut();
        Email = null;
        AccessToken = null;
    }

    // 성공했을 때만 그 계정의 이메일과 토큰을 들고 있는다
    private void KeepSession(Account account, AuthResult result)
    {
        if (!result.IsSuccess)
        {
            return;
        }

        Email = account.Email;
        AccessToken = result.AccessToken;
    }
}
