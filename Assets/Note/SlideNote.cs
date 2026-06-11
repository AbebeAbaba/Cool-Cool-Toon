using UnityEngine;
using UnityEngine.UI;

//スライドノーツ
public class SlideNote : Note
{
    [SerializeField] private Image noteImage;

    public float startOffset = 0.2f;
    public float judgeRadius = 5f; // 判定半径 調整
    public float allowedMissTime = 0.2f;

    private float missTimer = 0f;
    private bool isJudged = false;

    private Transform cursor;
    private float spawnTime;

    [Header("収縮円")]
    [SerializeField] private RectTransform circleEdge;

    [SerializeField] private float startScale = 2f;
    [SerializeField] private float endScale = 1f;
    private float timer = 0f;


    public void SetCursor(RectTransform cursorTransform)
    {
        cursor = cursorTransform;
    }

    protected override void Awake()
    {        
        base.Awake();

        if (noteImage == null)
        {
            noteImage = GetComponentInChildren<Image>();
        }

        if (circleEdge == null)
        {
            Transform child = transform.Find("CircleEdge");

            if (child != null)
                circleEdge = child.GetComponent<RectTransform>();
        }

        if (circleEdge != null)
        {
            circleEdge.localScale = Vector3.one * startScale;
        }
    }

    void Update()
    {
        
        if (isJudged) return;

        float currentTime = GetCurrentTime();
        float startTime = centerTime - startOffset;

        timer += Time.deltaTime;

        if (circleEdge != null)
        {
            float progressScale = Mathf.Clamp01(timer / centerTime);

            float scale = Mathf.Lerp(
                startScale,
                endScale,
                progressScale
            );

            circleEdge.localScale = Vector3.one * scale;
        }
        if (currentTime < startTime) return;

        // 判定中
        if (currentTime < centerTime)
        {
            float dist = Vector2.Distance(
                (Vector2)cursor.position,
                (Vector2)transform.position
            );

            if (dist > judgeRadius)
            {
                missTimer += Time.deltaTime;

                if (noteImage != null)
                    noteImage.color = Color.white; //change red to white
            }
            else
            {
                missTimer = 0f;

                if (noteImage != null)
                    noteImage.color = Color.white;
            }
        }
        else
        {
            Judge();
        }
    }

    //現在のノーツ時間
    float GetCurrentTime()
    {
        return Time.time - spawnTime;
    }

    //時間判定
    void Judge()
    {
        isJudged = true;

        if (missTimer <= allowedMissTime)
        {
            OnSuccess();
        }
        else
        {
            OnMiss();
        }
    }

    void OnSuccess()
    {
        Debug.Log("Slide Success");

        if (noteImage != null)
            noteImage.color = Color.green;

        base.OnHit(); // ← Note(Destroy）
    }

    void OnMiss()
    {
        Debug.Log("Slide Miss");

        if (noteImage != null)
            noteImage.color = Color.gray;

        Destroy(gameObject);
    }

    void Start()
    {
        spawnTime = Time.time;
    }
}