using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ZoneHighlight : MonoBehaviour
{
    private Renderer _renderer;
    private Material _material;
    private Color _originalColor;
    private bool _isHovering = false;

    // Semi-transparent highlight (green, alpha ~0.3)
    public Color hoverColor = new Color(0f, 1f, 0f, 0.3f);
    // Stronger highlight (red, alpha ~0.4)
    public Color clickColor = new Color(1f, 0f, 0f, 0.4f);

    void Start()
    {
        _renderer = GetComponent<Renderer>();
        _material = _renderer.material;

        if (_material.HasProperty("_BaseColor"))
        {
            _originalColor = _material.GetColor("_BaseColor");
            // Set default runtime original to alpha 0
            _originalColor.a = 0f;
            _material.SetColor("_BaseColor", _originalColor);
        }
        else if (_material.HasProperty("_Color"))
        {
            _originalColor = _material.color;
            _originalColor.a = 0f;
            _material.color = _originalColor;
        }
    }

    void OnMouseEnter()
    {
        _isHovering = true;
        SetColor(hoverColor);
    }

    void OnMouseExit()
    {
        _isHovering = false;
        SetColor(_originalColor);
    }

    void OnMouseDown()
    {
        SetColor(clickColor);
    }

    void OnMouseUp()
    {
        SetColor(_isHovering ? hoverColor : _originalColor);
    }

    private void SetColor(Color targetColor)
    {
        if (_material.HasProperty("_BaseColor"))
        {
            _material.SetColor("_BaseColor", targetColor);
        }
        else if (_material.HasProperty("_Color"))
        {
            _material.color = targetColor;
        }
    }
}
