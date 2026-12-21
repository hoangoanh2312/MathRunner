using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BackgroundFollower : MonoBehaviour
{
    private Camera targetCamera;
    private SpriteRenderer spriteRenderer;
    private float lastAspect = -1f;

    private void Awake()
    {
        targetCamera = GetComponentInParent<Camera>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        ConfigureRenderer();
        FitToCamera();
    }

    private void LateUpdate()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera != null && !Mathf.Approximately(lastAspect, targetCamera.aspect))
        {
            FitToCamera();
        }
    }

    public void Configure(Camera camera)
    {
        targetCamera = camera;
        spriteRenderer = GetComponent<SpriteRenderer>();
        ConfigureRenderer();
        FitToCamera();
    }

    private void ConfigureRenderer()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        spriteRenderer.enabled = true;
        spriteRenderer.color = Color.white;
        spriteRenderer.sortingLayerName = "Background";
        spriteRenderer.sortingOrder = -1000;

        Shader unlit = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (unlit == null)
        {
            unlit = Shader.Find("Sprites/Default");
        }

        if (unlit != null)
        {
            spriteRenderer.material = new Material(unlit);
        }
    }

    private void FitToCamera()
    {
        if (targetCamera == null || spriteRenderer == null || spriteRenderer.sprite == null)
        {
            return;
        }

        transform.SetParent(targetCamera.transform, false);
        transform.localPosition = new Vector3(0f, 0f, 15f);
        transform.localRotation = Quaternion.identity;

        float worldHeight = targetCamera.orthographicSize * 2f;
        float worldWidth = worldHeight * targetCamera.aspect;
        Vector2 spriteSize = spriteRenderer.sprite.bounds.size;
        float scale = Mathf.Max(worldWidth / spriteSize.x, worldHeight / spriteSize.y) * 1.01f;
        transform.localScale = new Vector3(scale, scale, 1f);
        lastAspect = targetCamera.aspect;
    }
}
