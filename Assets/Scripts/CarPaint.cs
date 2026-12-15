using UnityEngine;

public class CarPaint : MonoBehaviour
{
    [Tooltip("Renderers that receive the random paint color")]
    [SerializeField] private Renderer[] paintRenderers;

    [SerializeField] private float saturation = 0.75f;
    [SerializeField] private float brightness = 0.95f;

    private void Awake()
    {
        var block = new MaterialPropertyBlock();
        block.SetColor("_BaseColor", Color.HSVToRGB(Random.value, saturation, brightness));
        foreach (var r in paintRenderers)
        {
            if (r != null) r.SetPropertyBlock(block);
        }
    }
}
