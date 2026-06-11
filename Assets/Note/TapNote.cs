using UnityEngine;
using UnityEngine.UI;

// ノーツボタン
public enum NoteKey
{
    W, A, S, D
}

public class TapNote : Note
{
    [SerializeField] private Image noteImage;

    [Header("キー設定")]
    [SerializeField] private NoteKey noteKey;

    [Header("各キー画像")]
    [SerializeField] private Sprite wSprite;
    [SerializeField] private Sprite aSprite;
    [SerializeField] private Sprite sSprite;
    [SerializeField] private Sprite dSprite;

    [Header("収縮円")]
    [SerializeField] private RectTransform CircleEdge;
    [SerializeField] private float startScale = 2f;
    [SerializeField] private float endScale = 1f;
    [SerializeField] public float targetTime = 2f; // ノーツが中心に到達するまでの時間 調整

    private float timer = 0f;

    protected override void Awake()
    {
        base.Awake();

        ChangeNoteImage();

        if (CircleEdge == null)
        {
            Transform child = transform.Find("CircleEdge");

            if (child != null)
                CircleEdge = child.GetComponent<RectTransform>();
        }

        if (CircleEdge != null)
            CircleEdge.localScale = Vector3.one * startScale;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (CircleEdge != null)
        {
            CircleEdge.localPosition = Vector3.zero;

            float progress = Mathf.Clamp01(timer / targetTime);
            float scale = Mathf.Lerp(startScale, endScale, progress);

            CircleEdge.localScale = Vector3.one * scale;
        }

        //時間超過によるノーツ削除
        if (timer > targetTime + 0.3f)
        {
            Destroy(gameObject);
        }
    }

    //キー設定
    public void SetKey(NoteKey key)
    {
        noteKey = key;
        ChangeNoteImage();
    }

    private void ChangeNoteImage()
    {
        switch (noteKey)
        {
            case NoteKey.W:
                noteImage.sprite = wSprite;
                break;

            case NoteKey.A:
                noteImage.sprite = aSprite;
                break;

            case NoteKey.S:
                noteImage.sprite = sSprite;
                break;

            case NoteKey.D:
                noteImage.sprite = dSprite;
                break;
        }
    }

    public override void OnHit()
    {
        Debug.Log("TAP HIT");
        base.OnHit(); //Note (destroy)
    }

    public float GetCurrentTime()
    {
        return timer;
    }
}