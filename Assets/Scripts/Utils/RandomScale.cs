using UnityEngine;

public class RandomScale : MonoBehaviour
{
    [SerializeField, Min(0f)] private float minScale;
    [SerializeField, Min(0f)] private float maxScale;

    private void OnEnable()
    {
        float scale = Random.Range(minScale, maxScale);

        transform.localScale = new Vector3(scale, scale, scale);
    }
}
