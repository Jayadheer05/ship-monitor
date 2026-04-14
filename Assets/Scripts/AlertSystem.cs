using UnityEngine;
using System.Collections;
 
public class AlertSystem : MonoBehaviour
{
    public static AlertSystem Instance;
    
    private GameObject currentMarker;
    private Material markerMaterial;
    private float surfaceY = 5.0f;
    private Coroutine blinkCoroutine;
 
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
 
    public void SetSurfaceHeight(float y)
    {
        surfaceY = y;
    }
 
    public void TriggerAlert(GameObject cell, int row, int col, int layer)
    {
        ClearAlert();
 
        // Get the EXACT visual center of the container using the helper
        Vector3 containerCenter = ContainerBoundsHelper.GetContainerVisualCenter(cell);
        float containerTopY = ContainerBoundsHelper.GetContainerTopY(cell);
 
        // Create the alert marker
        currentMarker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        currentMarker.name = "AlertMarker";
        
        Destroy(currentMarker.GetComponent<Collider>()); // remove unneeded physics
        
        // Position on top of the ship surface, centered above the container
        currentMarker.transform.position = new Vector3(
            containerCenter.x,                    // Use exact visual center X
            containerTopY + surfaceY + 0.05f,     // Place above container top
            containerCenter.z                     // Use exact visual center Z
        );
        
        // Flat circular indicator (Cylinder scaled down on Y)
        currentMarker.transform.localScale = new Vector3(0.8f, 0.02f, 0.8f);
 
        // URP Transparent Material with Emissive properties
        Renderer renderer = currentMarker.GetComponent<Renderer>();
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit != null)
        {
            markerMaterial = new Material(urpLit);
            markerMaterial.SetFloat("_Surface", 1); // 1 = Transparent
            markerMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            markerMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            markerMaterial.SetInt("_ZWrite", 0);
            markerMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            markerMaterial.renderQueue = 3000;
            
            // Add a clean glow to avoid muddy look
            markerMaterial.EnableKeyword("_EMISSION");
            markerMaterial.SetColor("_EmissionColor", new Color(1f, 0.1f, 0.1f) * 1.5f);
        }
        else
        {
            // Fallback for standard
            markerMaterial = new Material(Shader.Find("Standard"));
            markerMaterial.SetFloat("_Mode", 3);
        }
 
        markerMaterial.color = new Color(1, 0, 0, 1);
        renderer.material = markerMaterial;
 
        // Add connecting vertical line (from container center to marker)
        LineRenderer line = currentMarker.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.SetPosition(0, containerCenter);              // Start at container visual center
        line.SetPosition(1, currentMarker.transform.position); // End at marker
        line.startWidth = 0.02f;
        line.endWidth = 0.02f;
        line.material = markerMaterial;
        line.useWorldSpace = true;
 
        if (gameObject.activeInHierarchy)
        {
            blinkCoroutine = StartCoroutine(BlinkRoutine());
        }
 
        if (UIManager.Instance)
        {
            UIManager.Instance.ShowAlert(row, col, layer);
        }
 
        // Debug visualization
        Debug.Log($"Alert triggered at Cell: {cell.name} | " +
                 $"Visual Center: {containerCenter} | " +
                 $"Top Y: {containerTopY}");
    }
 
    public void ClearAlert()
    {
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
 
        if (currentMarker != null)
        {
            Destroy(currentMarker);
            currentMarker = null;
        }
 
        if (UIManager.Instance)
        {
            UIManager.Instance.ClearAlert();
        }
    }
 
    private IEnumerator BlinkRoutine()
    {
        Vector3 baseScale = new Vector3(0.8f, 0.02f, 0.8f);
 
        while (currentMarker != null && markerMaterial != null)
        {
            // Smooth pulsing using PingPong (0 to 1)
            float t = Mathf.PingPong(Time.time * 2f, 1f);
            
            // Alpha pulse (smooth fade)
            Color c = markerMaterial.color;
            c.a = 0.4f + (t * 0.6f); 
            markerMaterial.color = c;
 
            // Scale pulse (1 to 1.25 expansion)
            float scaleMultiplier = 1f + (t * 0.25f);
            currentMarker.transform.localScale = new Vector3(baseScale.x * scaleMultiplier, baseScale.y, baseScale.z * scaleMultiplier);
 
            yield return null;
        }
    }
}