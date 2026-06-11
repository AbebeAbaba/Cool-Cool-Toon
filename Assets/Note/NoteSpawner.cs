using UnityEngine;
using System.Collections;


//譜面作成
public class NoteSpawner : MonoBehaviour
{
    public GameObject tapNotePrefab;
    public GameObject slideNotePrefab;
    public GameObject slideLinePrefab;
    public Transform notesParent;
    public RectTransform judgeCircle;
    public float spawnRadius = 150f;
    [SerializeField] private RectTransform cursorTransform;

    public enum NoteType
    {
    Tap, Slide
    }

    [System.Serializable]
    public class NoteData
    {
    public float time;
    public NoteKey key;
    public float angle;

    public NoteType type;   // ノーツの種類

    // Slide専用
    public int slideCount;      // 何個出すか
    public bool clockwise;      // 右回りか
    }


    
    //譜面
    public NoteData[] chart;
    void Start()
    {
        foreach (NoteData note in chart)
        {
            StartCoroutine(SpawnAfterTime(note));
        }
    }

    //ノーツ生成
    IEnumerator SpawnAfterTime(NoteData data)
    {
        yield return new WaitForSeconds(data.time);

        // Slide専用処理
        if (data.type == NoteType.Slide)
        {
            float step = 22.5f;

            GameObject previousObj = null;

            for (int i = 0; i < data.slideCount; i++)
            {
                float angleOffset = step * i;

                if (!data.clockwise)
                    angleOffset *= -1;

                float angle = data.angle + angleOffset;

                GameObject obj = Instantiate(slideNotePrefab, notesParent);

                SlideNote slide = obj.GetComponent<SlideNote>();

                if (slide != null)
                {
                    slide.SetCursor(cursorTransform);
                    slide.centerTime = 0.7f + i * 0.1f;
                }

                RectTransform rt = obj.GetComponent<RectTransform>();
                rt.anchoredPosition = GetPositionFromAngle(angle);

                //前のノーツと線を繋ぐ
                if (previousObj != null)
                {
                    CreateSlideLine(previousObj, obj);
                }

                previousObj = obj;
            }

            yield break;
        }

        GameObject objTap = Instantiate(tapNotePrefab, notesParent);

        Note note = objTap.GetComponent<Note>();

        TapNote tap = objTap.GetComponent<TapNote>();
        if (tap != null)
        {
            tap.SetKey(data.key);
            note.centerTime = tap.targetTime;
        }

        note.key = data.key;

        RectTransform rtTap = objTap.GetComponent<RectTransform>();
        rtTap.anchoredPosition = GetPositionFromAngle(data.angle);
    }



    Vector2 GetPositionFromAngle(float angleDegree)
    {
        Debug.Log("Note");
        //中央出現 (角度-1で指定)
        if(angleDegree == -1)
        {
           return new Vector2(0,0) ;
        }

        float rad = angleDegree * Mathf.Deg2Rad;
        
        float x = Mathf.Cos(rad) * spawnRadius;
        float y = Mathf.Sin(rad) * spawnRadius;
        
        return new Vector2(x, y);
    }

    void CreateSlideLine(GameObject a, GameObject b)
    {
        if (slideLinePrefab == null)
        {
            Debug.LogError("slideLinePrefab が未設定");
            return;
        }

        GameObject lineObj = Instantiate(slideLinePrefab, notesParent);

        RectTransform lineRt = lineObj.GetComponent<RectTransform>();

        if (lineRt == null)
        {
            Debug.LogError("RectTransform がない");
            return;
        }

        Vector2 posA = a.GetComponent<RectTransform>().anchoredPosition;
        Vector2 posB = b.GetComponent<RectTransform>().anchoredPosition;

        lineRt.anchoredPosition = (posA + posB) / 2f;

        float distance = Vector2.Distance(posA, posB);

        lineRt.sizeDelta = new Vector2(distance, 20f);

        Vector2 dir = posB - posA;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        lineRt.rotation = Quaternion.Euler(0, 0, angle);
    }
    
}
