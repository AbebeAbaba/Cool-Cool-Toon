using UnityEngine;

//tap slide両方の基底クラス
public class Note : MonoBehaviour
{
    public NoteKey key;
    public float centerTime; //判定時間(perfect)

    public RectTransform rectTransform { get; private set; }

    //共通の初期化
    protected virtual void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    //ノーツ削除
    public virtual void OnHit()
    {
        Destroy(gameObject);
    }
}