using UnityEngine;

// Supabase 프로젝트의 주소와 공개 키를 담는 설정 에셋.
// Assets/Resources/SupabaseConfig.asset으로 만들어 쓰고, 저장소에는 올리지 않는다(.gitignore)
[CreateAssetMenu(fileName = "SupabaseConfig", menuName = "CapybaraClicker/Supabase Config")]
public class SupabaseConfig : ScriptableObject
{
    [SerializeField] private string _url;
    [SerializeField] private string _publishableKey;

    public string Url => _url;
    public string PublishableKey => _publishableKey;
}
