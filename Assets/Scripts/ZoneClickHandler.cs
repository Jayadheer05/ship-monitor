using UnityEngine;

public class ZoneClickHandler : MonoBehaviour
{
    void OnMouseDown()
    {
        Debug.Log(gameObject.name + " clicked");
    }
}