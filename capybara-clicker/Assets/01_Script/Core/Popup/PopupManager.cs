using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.InputSystem;
using UnityEngine.ResourceManagement.AsyncOperations;

// 팝업 프리팹을 어드레서블로 한 번에 불러와, 타입으로 열고 연 순서대로 닫는 매니저.
// 새 팝업은 Popup을 상속한 프리팹에 popup 라벨만 붙이면 되고, 이 클래스는 고치지 않는다
public class PopupManager : SingletonBehaviour<PopupManager>
{
    private const string PopupLabel = "popup";

    [SerializeField] private Transform _root;

    // 팝업 타입마다 하나씩 있는 프리팹
    private readonly Dictionary<Type, Popup> _prefabs = new Dictionary<Type, Popup>();

    // 지금 열려 있는 팝업 (마지막이 맨 위)
    private readonly List<Popup> _opened = new List<Popup>();

    private AsyncOperationHandle<IList<GameObject>> _handle;

    // 팝업 프리팹을 모두 불러왔는지
    public bool IsLoaded { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스로 파괴될 객체라면 더 진행하지 않는다
        if (Instance != this)
        {
            return;
        }

        // popup 라벨이 붙은 프리팹을 모두 불러온다
        _handle = Addressables.LoadAssetsAsync<GameObject>(PopupLabel, null);
        _handle.Completed += OnLoaded;
    }

    protected override void OnDestroy()
    {
        // 불러온 프리팹의 메모리를 돌려준다
        if (_handle.IsValid())
        {
            Addressables.Release(_handle);
        }

        base.OnDestroy();
    }

    private void Update()
    {
        // 뒤로가기(ESC)를 누르면 맨 위 팝업부터 닫는다
        bool isBackPressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        if (isBackPressed && _opened.Count > 0)
        {
            Close(_opened[_opened.Count - 1]);
        }
    }

    public T Show<T>() where T : Popup
    {
        // 1. 타입으로 프리팹을 찾는다
        if (!_prefabs.TryGetValue(typeof(T), out Popup prefab))
        {
            throw new InvalidOperationException($"{typeof(T).Name} 프리팹이 없습니다. {PopupLabel} 라벨을 확인하세요.");
        }

        // 2. 새로 만들어 맨 위에 올린다
        T popup = (T)Instantiate(prefab, _root);
        _opened.Add(popup);
        return popup;
    }

    public void Close(Popup popup)
    {
        // 닫을 수 없는 때이거나 이미 닫힌 팝업이면 아무것도 하지 않는다
        if (popup == null || !popup.CanClose || !_opened.Remove(popup))
        {
            return;
        }

        Destroy(popup.gameObject);
    }

    private void OnLoaded(AsyncOperationHandle<IList<GameObject>> handle)
    {
        if (handle.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.LogError($"{PopupLabel} 라벨의 프리팹을 불러오지 못했습니다.");
            return;
        }

        // 프리팹에 붙은 팝업의 타입을 키로 등록한다
        foreach (GameObject prefab in handle.Result)
        {
            Popup popup = prefab.GetComponent<Popup>();
            _prefabs[popup.GetType()] = popup;
        }

        IsLoaded = true;
    }
}
