using UnityEngine;

//複数のslide noteをつなぐ線
public class SlideLine : MonoBehaviour
{
    public float lifeTime = 2f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
}