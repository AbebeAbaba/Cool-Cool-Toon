using UnityEngine;
using UnityEngine.InputSystem;

public class InputJudge : MonoBehaviour
{
    [SerializeField] RectTransform cursor;
    [SerializeField] RectTransform notesParent;
    [SerializeField] GameObject judgeTextPrefab;

    [Header("距離判定")]
    public float hitRadius = 60f;

    [Header("タイミング判定")]
    public float perfectTime = 0.1f;
    public float goodTime = 0.3f;
    public float badTime = 0.5f;

    //対応キー入力
    void Update()
    {
    if (Keyboard.current.wKey.wasPressedThisFrame) TryHit(NoteKey.W);
    if (Keyboard.current.aKey.wasPressedThisFrame) TryHit(NoteKey.A);
    if (Keyboard.current.sKey.wasPressedThisFrame) TryHit(NoteKey.S);
    if (Keyboard.current.dKey.wasPressedThisFrame) TryHit(NoteKey.D);
    }

    //ノーツ判定
    void TryHit(NoteKey key)
    {
        TapNote target = null;
        float closestTimeDiff = float.MaxValue;


        //全ノーツから判定対象を探す
        foreach (Transform child in notesParent)
        {
            TapNote note = child.GetComponent<TapNote>();
            if (note == null) continue;
            if (note.key != key) continue;

            float currentTime = note.GetCurrentTime();

            float delta = note.centerTime - currentTime;

            if (Mathf.Abs(delta) > badTime) continue;

            float timeDiff = Mathf.Abs(delta);

            if (timeDiff < closestTimeDiff)
            {
                closestTimeDiff = timeDiff;
                target = note;
            }
        }

        if (target == null)
        {
            Debug.Log("MISS（ノーツなし）");
            return;
        }

        //距離
        float dist = Vector2.Distance(
            cursor.anchoredPosition,
            target.GetComponent<RectTransform>().anchoredPosition
        );

        //距離判定
        if (dist > hitRadius)
        {
            Debug.Log("MISS（距離）");
            return;
        }

        //時間判定
        string result = JudgeTiming(closestTimeDiff);

        Debug.Log(result);

        ShowJudge(result, target.GetComponent<RectTransform>().anchoredPosition);
        Destroy(target.gameObject);
    }

    //判定時間
    string JudgeTiming(float diff)
    {
        if (diff <= perfectTime) return "COOL";
        if (diff <= goodTime) return "GOOD";
        if (diff <= badTime) return "BAD";
        return "MISS";
    }

    void ShowJudge(string text, Vector2 position)
    {
        GameObject obj = Instantiate(judgeTextPrefab, notesParent);

        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = position + new Vector2(0, 10); // 少し上に表示

        TMPro.TextMeshProUGUI tmp = obj.GetComponent<TMPro.TextMeshProUGUI>();
        tmp.text = text;

        //判定で色変える
        switch (text)
        {
            case "COOL": tmp.color = Color.yellow; break;
            case "GOOD": tmp.color = Color.green; break;
            case "BAD": tmp.color = Color.blue; break;
            case "MISS": tmp.color = Color.red; break;
        }

        Destroy(obj, 1f);
    }
}