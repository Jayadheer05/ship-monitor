using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    
    private Text statusText;
    private Text locationText;
    private GameObject panel;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        SetupUI();
    }

    void SetupUI()
    {
        // Create Canvas Drop-in
        GameObject canvasGO = new GameObject("UIManagerCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGO.AddComponent<GraphicRaycaster>();

        // Create Side Panel
        panel = new GameObject("SidePanel");
        panel.transform.SetParent(canvasGO.transform, false);
        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0.1f, 0.1f, 0.12f, 0.9f); // clean dark background
        
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 0.5f);
        rt.anchorMax = new Vector2(0, 0.5f);
        rt.pivot = new Vector2(0, 0.5f);
        rt.sizeDelta = new Vector2(350, 220);
        rt.anchoredPosition = new Vector2(20, 0); // slightly off edge

        // Create Title Text
        GameObject titleGO = new GameObject("TitleText");
        titleGO.transform.SetParent(panel.transform, false);
        Text titleText = titleGO.AddComponent<Text>();
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleText.color = new Color(0.8f, 0.8f, 0.8f);
        titleText.text = "CONTAINER ALERT SYSTEM";
        titleText.fontSize = 22;
        titleText.fontStyle = FontStyle.Bold;
        titleText.alignment = TextAnchor.UpperCenter;
        
        RectTransform tRt = titleText.GetComponent<RectTransform>();
        tRt.anchorMin = new Vector2(0, 1);
        tRt.anchorMax = new Vector2(1, 1);
        tRt.offsetMin = new Vector2(10, -40);
        tRt.offsetMax = new Vector2(-10, -10);

        // Modify Status Text anchors
        GameObject statusGO = new GameObject("StatusText");
        statusGO.transform.SetParent(panel.transform, false);
        statusText = statusGO.AddComponent<Text>();
        statusText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        statusText.fontSize = 20;
        statusText.fontStyle = FontStyle.Bold;
        statusText.alignment = TextAnchor.MiddleCenter;
        
        RectTransform sRt = statusText.GetComponent<RectTransform>();
        sRt.anchorMin = new Vector2(0, 0.5f);
        sRt.anchorMax = new Vector2(1, 1);
        sRt.offsetMin = new Vector2(10, -80);
        sRt.offsetMax = new Vector2(-10, -40);

        // Modify Location Text anchors
        GameObject locGO = new GameObject("LocationText");
        locGO.transform.SetParent(panel.transform, false);
        locationText = locGO.AddComponent<Text>();
        locationText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        locationText.color = Color.white;
        locationText.fontSize = 18;
        locationText.alignment = TextAnchor.UpperLeft;
        
        RectTransform lRt = locationText.GetComponent<RectTransform>();
        lRt.anchorMin = new Vector2(0, 0);
        lRt.anchorMax = new Vector2(1, 0.5f);
        lRt.offsetMin = new Vector2(20, 10);
        lRt.offsetMax = new Vector2(-10, -10);

        ClearAlert();
    }

    public void ShowAlert(int row, int col, int layer)
    {
        if (statusText)
        {
            statusText.text = "⚠ Container Unlocked";
            statusText.color = new Color(1f, 0.3f, 0.3f); // nice red
        }
        if (locationText)
        {
            locationText.text = $"Row: {row}\nColumn: {col}\nLayer: {layer}\nTime: {System.DateTime.Now.ToString("HH:mm:ss")}";
        }
    }

    public void ClearAlert()
    {
        if (statusText)
        {
            statusText.text = "All Containers Secure";
            statusText.color = new Color(0.3f, 1f, 0.3f); // nice green
        }
        if (locationText)
        {
            locationText.text = "";
        }
    }
}
