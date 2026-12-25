using System;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 입력을 규칙으로 검사하고, 로그인 → 기획 데이터 → 유저 데이터 순서로 불러와 게임을 시작하는 로그인 화면
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    // 씬을 켜기 직전에 멈추는 진행률 (allowSceneActivation이 false일 때)
    private const float LoadReadyProgress = 0.9f;

    [Header("입력")]
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    [Header("로딩")]
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private readonly LogInOrRegisterUseCase _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

    // Account와 같은 규칙을 쓰므로 화면에 규칙을 다시 적지 않는다
    private readonly ISpecification<string> _emailRule = new EmailSpecification();
    private readonly ISpecification<string> _passwordRule = new PasswordSpecification();

    private void Start()
    {
        _messageText.text = string.Empty;
        _loginButton.interactable = false;
        _loadingPanel.SetActive(false);

        // 글자를 칠 때마다 검사한다
        _emailInputField.onValueChanged.AddListener(OnInputChanged);
        _passwordInputField.onValueChanged.AddListener(OnInputChanged);
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnInputChanged(string _)
    {
        // 처음으로 어긋난 규칙의 안내 문구를 보여 주고, 모두 지켰을 때만 버튼을 켠다
        string error = FindInputError();
        _messageText.text = error ?? string.Empty;
        _loginButton.interactable = error == null;
    }

    private string FindInputError()
    {
        if (!_emailRule.IsSatisfiedBy(_emailInputField.text))
        {
            return _emailRule.ErrorMessage;
        }

        return _passwordRule.IsSatisfiedBy(_passwordInputField.text) ? null : _passwordRule.ErrorMessage;
    }

    private void OnLoginButtonClicked()
    {
        StartGameAsync().Forget();
    }

    private async UniTaskVoid StartGameAsync()
    {
        // 응답을 기다리는 동안 두 번 누르지 못하게 한다
        _loginButton.interactable = false;
        try
        {
            // 1. 로그인한다
            AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInputField.text, _passwordInputField.text);
            if (!result.IsSuccess)
            {
                ShowFailure(GetFailMessage(result.FailReason));
                return;
            }

            // 2. 기획 데이터와 서버 시각을 받는다
            await GameSpecManager.Instance.LoadAsync();
            await SyncServerClockAsync();

            // 3. 유저 데이터를 불러온다
            await PlayerDataManager.Instance.LoadAsync(result.AccessToken);

            // 4. 게임을 시작한다
            await LoadGameSceneAsync();
        }
        catch (Exception exception)
        {
            // 어느 요청이 실패해도 여기서 한 번에 처리한다
            Debug.LogException(exception);
            ShowFailure("게임을 불러오지 못했습니다. 잠시 뒤 다시 시도해 주세요.");
        }
    }

    private static async UniTask SyncServerClockAsync()
    {
        // 출석과 룰렛을 서버 날짜로 판정하므로, 시각을 받지 못하면 게임을 시작하지 않는다
        if (!await ServerClock.SyncAsync())
        {
            throw new InvalidOperationException("서버 시각을 받지 못했습니다.");
        }
    }

    private async UniTask LoadGameSceneAsync()
    {
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);

        // 진행률을 100%까지 보여 준 뒤에 씬이 바뀌도록 켜지는 것을 잠시 막는다
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);
        operation.allowSceneActivation = false;
        while (operation.progress < LoadReadyProgress)
        {
            ShowProgress(operation.progress / LoadReadyProgress);
            await UniTask.Yield();
        }

        ShowProgress(1f);
        await UniTask.Yield();
        operation.allowSceneActivation = true;
    }

    private void ShowProgress(float progress)
    {
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }

    private void ShowFailure(string message)
    {
        _messageText.text = message;
        _loginButton.interactable = true;
    }

    private static string GetFailMessage(AuthFailReason? failReason)
    {
        return failReason switch
        {
            AuthFailReason.EmailAlreadyExists => "이미 가입된 이메일입니다.",
            AuthFailReason.AccountNotFound => "가입되지 않은 계정입니다.",
            AuthFailReason.WrongPassword => "비밀번호가 맞지 않습니다.",
            AuthFailReason.InvalidCredentials => "이메일 또는 비밀번호가 맞지 않습니다.",
            _ => "로그인하지 못했습니다. 잠시 뒤 다시 시도해 주세요."
        };
    }
}
