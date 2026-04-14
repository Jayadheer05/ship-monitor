using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class ESP32Handler : MonoBehaviour
{
    [Header("Network Settings")]
    public string url = "http://192.168.4.1/data";
    public float fetchInterval = 2f;
    
    [Header("Simulation")]
    public bool useSimulationMode = true;

    [Header("Hardware Target Cell (If Data Exists)")]
    // Maps ESP32 input to one specific logical grid cell
    public int espTargetRow = 2;
    public int espTargetCol = 2;
    public int espTargetLayer = 1;

    private bool hasShownError = false;

    void Start()
    {
        StartCoroutine(FetchLoop());
        
        if (useSimulationMode)
        {
            StartCoroutine(SimulationLoop());
            Debug.Log("ESP32Handler: Simulation mode active. Press Space/Return to simulate random trigger. Press C to clear.");
        }
    }

    IEnumerator FetchLoop()
    {
        while (true)
        {
            yield return StartCoroutine(GetData());
            yield return new WaitForSeconds(fetchInterval);
        }
    }

    IEnumerator GetData()
    {
        UnityWebRequest request = null;

        try
        {
            request = UnityWebRequest.Get(url);
            request.timeout = 2; // Prevent hanging on missing network
        }
        catch (System.Exception)
        {
            if (hasShownError == false)
            {
                Debug.LogWarning("ESP32 connection failed. Switching to simulation mode.");
                hasShownError = true;
            }
            yield break;
        }

        yield return request.SendWebRequest();

        // Clean error handling logic: Do NOT spam, show only ONE warning
        if (request.result == UnityWebRequest.Result.ConnectionError || 
            request.result == UnityWebRequest.Result.ProtocolError || 
            request.result == UnityWebRequest.Result.DataProcessingError)
        {
            if (hasShownError == false)
            {
                Debug.LogWarning("ESP32 connection failed. Switching to simulation mode.");
                hasShownError = true;
            }
        }
        else if (request.result == UnityWebRequest.Result.Success)
        {
            hasShownError = false; // Reset if we connect successfully
            try
            {
                string json = request.downloadHandler.text;
                ProcessData(json);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"ESP32 Data Parse Exception: {e.Message}");
            }
        }
        
        request.Dispose();
    }

    void ProcessData(string json)
    {
        // Simple string check to match ESP32 typical triggers
        // Adjust condition to match exact ESP32 json output logic
        if (json.Contains("alert") || json.Contains("unlocked") || json.Contains("true")) 
        {
            TriggerHardwareAlert();
        }
        else
        {
            if (AlertSystem.Instance != null) 
                AlertSystem.Instance.ClearAlert();
        }
    }

    void TriggerHardwareAlert()
    {
        if (GridManager.Instance == null || AlertSystem.Instance == null) return;

        GameObject cell = GridManager.Instance.GetCell(espTargetRow, espTargetCol, espTargetLayer);
        if (cell != null)
        {
            AlertSystem.Instance.TriggerAlert(cell, espTargetRow, espTargetCol, espTargetLayer);
        }
    }

    IEnumerator SimulationLoop()
    {
        while (useSimulationMode)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            {
                if (GridManager.Instance != null && AlertSystem.Instance != null)
                {
                    // Simulate random cell hit
                    int r = Random.Range(1, GridManager.Instance.rows + 1);
                    int c = Random.Range(1, GridManager.Instance.cols + 1);
                    int l = Random.Range(1, GridManager.Instance.layers + 1);

                    GameObject cell = GridManager.Instance.GetCell(r, c, l);
                    if (cell != null)
                    {
                        AlertSystem.Instance.TriggerAlert(cell, r, c, l);
                        Debug.Log($"Simulation triggered cell: R{r} C{c} L{l}");
                    }
                }
            }
            
            if (Input.GetKeyDown(KeyCode.C))
            {
                if (AlertSystem.Instance != null) AlertSystem.Instance.ClearAlert();
            }
            
            yield return null;
        }
    }
}
