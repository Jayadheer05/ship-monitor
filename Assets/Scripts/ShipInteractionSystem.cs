using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

#if UNITY_EDITOR
using UnityEditor;
#endif

public class ShipInteractionSystem : MonoBehaviour
{
    private Camera mainCamera;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void InitializeSystem()
    {
        // Try to find the manager in scene
        GameObject existingManager = GameObject.Find("ShipInteractionZones_System");
        if (existingManager != null)
        {
            // Already generated in scene, let's make sure it has the script attached
            if (existingManager.GetComponent<ShipInteractionSystem>() == null)
            {
                existingManager.AddComponent<ShipInteractionSystem>();
            }
            return;
        }

        GameObject shipModel = GameObject.Find("uploads_files_2421136_CargoshipBLEND");
        if (shipModel == null) return;

        GameObject manager = new GameObject("ShipInteractionZones_System");
        manager.AddComponent<ShipInteractionSystem>();

        GenerateZonesInternal(shipModel, manager.transform);
    }

#if UNITY_EDITOR
    [MenuItem("Ship Tools/Generate Interaction Zones")]
    public static void GenerateZonesEditor()
    {
        GameObject shipModel = GameObject.Find("uploads_files_2421136_CargoshipBLEND");
        if (shipModel == null)
        {
            Debug.LogError("Error: Could not find Ship GameObject 'uploads_files_2421136_CargoshipBLEND'.");
            return;
        }

        GameObject zoneManager = GameObject.Find("ShipInteractionZones_System");
        if (zoneManager != null)
        {
            DestroyImmediate(zoneManager);
        }
        
        zoneManager = new GameObject("ShipInteractionZones_System");
        zoneManager.AddComponent<ShipInteractionSystem>();

        GenerateZonesInternal(shipModel, zoneManager.transform);

        Debug.Log("Successfully generated 3 Interaction Zones!");
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
    }
#endif

    private static void GenerateZonesInternal(GameObject shipModel, Transform parent)
    {
        Renderer[] renderers = shipModel.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return;
        
        Bounds shipBounds = renderers[0].bounds;
        foreach (var r in renderers)
        {
            shipBounds.Encapsulate(r.bounds);
        }

        bool isZLongest = shipBounds.size.z > shipBounds.size.x;
        float length = isZLongest ? shipBounds.size.z : shipBounds.size.x;
        float width = isZLongest ? shipBounds.size.x : shipBounds.size.z;
        float topY = shipBounds.max.y;
        
        // Front, Middle, Back logic
        string[] zoneNames = isZLongest ? new string[] { "Zone_C", "Zone_B", "Zone_A" } : new string[] { "Zone_A", "Zone_B", "Zone_C" };
        
        float sectionLength = length / 3f;

        for (int i = 0; i < 3; i++)
        {
            GameObject zoneObj = new GameObject(zoneNames[i]);
            zoneObj.transform.parent = parent;

            float zCenter = 0;
            float xCenter = 0;

            if (isZLongest)
            {
                zCenter = shipBounds.min.z + (sectionLength / 2f) + (i * sectionLength);
                xCenter = shipBounds.center.x;
                zoneObj.transform.position = new Vector3(xCenter, topY + 0.1f, zCenter);
            }
            else
            {
                xCenter = shipBounds.min.x + (sectionLength / 2f) + (i * sectionLength);
                zCenter = shipBounds.center.z;
                zoneObj.transform.position = new Vector3(xCenter, topY + 0.1f, zCenter);
            }

            BoxCollider col = zoneObj.AddComponent<BoxCollider>();
            col.size = isZLongest ? new Vector3(width, 0.5f, sectionLength) : new Vector3(sectionLength, 0.5f, width);
        }
    }

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null) return;
        }

        bool clicked = false;
        Vector3 mousePosition = Vector3.zero;

#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            clicked = true;
            mousePosition = Mouse.current.position.ReadValue();
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (!clicked && Input.GetMouseButtonDown(0))
        {
            clicked = true;
            mousePosition = Input.mousePosition;
        }
#else
        // Fallback condition when neither preprocessor explicit macro captures it
        if (!clicked && Input.GetMouseButtonDown(0))
        {
            clicked = true;
            mousePosition = Input.mousePosition;
        }
#endif

        if (clicked)
        {
            Ray ray = mainCamera.ScreenPointToRay(mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider != null && hit.collider.gameObject.name.StartsWith("Zone_"))
                {
                    Debug.Log("Clicked on: " + hit.collider.gameObject.name);
                }
            }
        }
    }
}
