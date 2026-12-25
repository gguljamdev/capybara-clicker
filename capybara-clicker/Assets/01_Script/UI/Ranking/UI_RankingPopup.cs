using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 상위 유저와 내 순위를 보여 주는 랭킹 팝업
public class UI_RankingPopup : Popup
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _refreshButton;
    [SerializeField] private Transform _content;
    [SerializeField] private UI_RankingItem _itemPrefab;
    [SerializeField] private UI_RankingItem _myItem;
    [SerializeField] private TextMeshProUGUI _messageText;

    private readonly List<UI_RankingItem> _items = new List<UI_RankingItem>();

    private void Awake()
    {
        _closeButton.onClick.AddListener(Close);
        _refreshButton.onClick.AddListener(OnRefreshButtonClicked);
    }

    private void Start()
    {
        // 전에 받은 랭킹을 먼저 보여 주고, 새 랭킹을 요청한다
        RankingManager.Instance.OnRankingChanged += Draw;
        Draw();
        RefreshAsync().Forget();
    }

    private void OnDestroy()
    {
        if (RankingManager.Instance != null)
        {
            RankingManager.Instance.OnRankingChanged -= Draw;
        }
    }

    private void OnRefreshButtonClicked()
    {
        RefreshAsync().Forget();
    }

    private async UniTaskVoid RefreshAsync()
    {
        // 응답을 기다리는 동안 두 번 누르지 못하게 한다
        _refreshButton.interactable = false;
        _messageText.text = "랭킹을 불러오는 중...";

        string message = string.Empty;
        try
        {
            await RankingManager.Instance.RefreshAsync();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            message = "랭킹을 불러오지 못했습니다. 다시 눌러 주세요.";
        }

        // 기다리는 동안 팝업을 닫았으면 그릴 곳이 없다
        if (this == null)
        {
            return;
        }

        _messageText.text = message;
        _refreshButton.interactable = true;
    }

    private void Draw()
    {
        Ranking ranking = RankingManager.Instance.Current;
        int count = ranking == null ? 0 : ranking.Entries.Count;

        // 모자란 줄만 새로 만들고, 만들어 둔 줄은 다시 쓴다
        while (_items.Count < count)
        {
            _items.Add(Instantiate(_itemPrefab, _content));
        }

        for (int i = 0; i < _items.Count; i++)
        {
            _items[i].gameObject.SetActive(i < count);
            if (i < count)
            {
                _items[i].Bind(ranking.Entries[i]);
            }
        }

        // 저장한 기록이 없으면 내 순위를 숨긴다
        RankingEntry? mine = ranking?.Mine;
        _myItem.gameObject.SetActive(mine != null);
        if (mine != null)
        {
            _myItem.Bind(mine.Value);
        }
    }
}
