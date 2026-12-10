// MADE WITH GEMINI 
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class AnimatedWaterTexture : MonoBehaviour
{
    [SerializeField] private Texture2D[] frames;
    [SerializeField] private float framesPerSecond = 15f;

    [Header("Current Scrolling")]
    [SerializeField] private float waterSpeed = 0f; // m/s from per_block_water_speed
    [SerializeField] private Vector2 scrollAxis = new Vector2(0f, 1f); 
    [SerializeField] private float speedMultiplier = 0.05f; // keep positive; lower = slower

    private Renderer rend;
    private Material mat;
    private int texturePropId;
    private int lastFrame = -1;
    private Vector2 currentOffset = Vector2.zero;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        mat = rend.material;
        texturePropId = Shader.PropertyToID("_MainTex");
    }

    public void SetWaterSpeed(float speed)
    {
        waterSpeed = speed;
    }

    void Update()
    {
        // 1. Cycle ripple frames
        if (frames != null && frames.Length > 0)
        {
            int index = Mathf.FloorToInt(Time.time * framesPerSecond) % frames.Length; // check to time.time in unity; check timer alternatives
            if (index != lastFrame)
            {
                mat.SetTexture(texturePropId, frames[index]);
                lastFrame = index;
            }
        }

        // 2. Scroll texture in the direction and magnitude of waterSpeed
        if (Mathf.Abs(waterSpeed) > 0.0001f && scrollAxis.sqrMagnitude > 0.0001f)
        {
            Vector2 tiling = mat.GetTextureScale(texturePropId);
            float uvPerMeter = Mathf.Abs(scrollAxis.y) >= Mathf.Abs(scrollAxis.x)
                ? tiling.y / Mathf.Max(transform.lossyScale.z, 0.0001f)
                : tiling.x / Mathf.Max(transform.lossyScale.x, 0.0001f);

            currentOffset += scrollAxis.normalized * (waterSpeed * uvPerMeter * speedMultiplier * Time.deltaTime);

            // Wrap offset to prevent floating-point drift over long sessions
            currentOffset.x %= 1f;
            currentOffset.y %= 1f;

            mat.SetTextureOffset(texturePropId, currentOffset);
        }
    }
}