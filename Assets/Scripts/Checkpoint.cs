using UnityEngine;

public interface ICheckpointListener
{
    void OnCheckpointReached(int checkpointIndex);
}

public class Checkpoint : MonoBehaviour
{
    [Tooltip("Order of this checkpoint along the track")]
    [SerializeField] private int index;

    public int Index
    {
        get => index;
        set => index = value;
    }

    [HideInInspector] public TrackManager trackManager;

    [SerializeField] private Renderer checkpointRenderer;

    [Tooltip("Glow strength for colored (saturated) checkpoints; white ones don't glow")]
    [SerializeField] private float emissionIntensity = 2f;

    public void SetColor(Color color)
    {
        if (checkpointRenderer == null) checkpointRenderer = GetComponent<Renderer>();
        if (checkpointRenderer == null) return;

        checkpointRenderer.material.color = color;
        Color.RGBToHSV(color, out _, out float saturation, out _);
        checkpointRenderer.material.SetColor("_EmissionColor", color * saturation * emissionIntensity);
    }

    private void OnTriggerEnter(Collider other)
    {
        var listener = other.GetComponentInParent<ICheckpointListener>();
        if (listener != null)
        {
            listener.OnCheckpointReached(index);
        }
    }
}
