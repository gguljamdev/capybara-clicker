using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 받을 수 있는 보상 개수를 배지로 보여 주고, 누르면 퀘스트 팝업을 여는 버튼
public class UI_QuestButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _badge;
    [SerializeField] private TextMeshProUGUI _badgeText;

    private void Start()
    {
        if (!AccountManager.IsLoggedIn)
        {
            return;
        }

        _button.onClick.AddListener(OpenPopup);
        QuestManager.Instance.OnQuestChanged += OnQuestChanged;
        Refresh();
    }

    private void OnDestroy()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestChanged -= OnQuestChanged;
        }
    }

    private void OpenPopup()
    {
        PopupManager.Instance.Show<UI_QuestPopup>();
    }

    private void OnQuestChanged(IReadOnlyQuest quest)
    {
        Refresh();
    }

    private void Refresh()
    {
        int count = QuestManager.Instance.ClaimableCount;
        _badge.SetActive(count > 0);
        _badgeText.text = count.ToString();
    }
}
