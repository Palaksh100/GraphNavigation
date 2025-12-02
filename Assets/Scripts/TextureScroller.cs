using UnityEngine;

public class TextureScroller : MonoBehaviour
{
    public float scrollSpeed=0.5f;
    private Material mat;
    private Vector2 offset;
    void Start()
    {
        mat = GetComponent<SpriteRenderer>().material;
    }

    void Update()
    {
        offset.x += scrollSpeed * Time.deltaTime;
        mat.mainTextureOffset = offset;        
    }
}
