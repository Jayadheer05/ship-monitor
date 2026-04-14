using UnityEngine;

/// <summary>
/// Utility class to accurately find the visual center and bounds of container cells.
/// Handles cases where the cell GameObject is empty and contains mesh children.
/// </summary>
public static class ContainerBoundsHelper
{
    /// <summary>
    /// Gets the exact visual center of a container cell by analyzing all child renderers.
    /// Works recursively, so it finds meshes nested at any depth.
    /// </summary>
    /// <param name="cellGameObject">The parent cell GameObject (should be empty)</param>
    /// <returns>World-space position of the container's visual center</returns>
    public static Vector3 GetContainerVisualCenter(GameObject cellGameObject)
    {
        if (cellGameObject == null)
        {
            Debug.LogError("ContainerBoundsHelper: cellGameObject is null!");
            return Vector3.zero;
        }

        // Get all renderers in this cell and children
        Renderer[] renderers = cellGameObject.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
        {
            Debug.LogWarning($"ContainerBoundsHelper: Cell '{cellGameObject.name}' has no Renderer children. " +
                           "Falling back to cell transform position.", cellGameObject);
            return cellGameObject.transform.position;
        }

        // Calculate combined bounds from all renderers
        Bounds combinedBounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            combinedBounds.Encapsulate(renderers[i].bounds);
        }

        return combinedBounds.center;
    }

    /// <summary>
    /// Gets the top surface Y position of a container (useful for marker placement above it).
    /// </summary>
    /// <param name="cellGameObject">The parent cell GameObject</param>
    /// <returns>World-space Y coordinate of the top of the container</returns>
    public static float GetContainerTopY(GameObject cellGameObject)
    {
        if (cellGameObject == null) return 0f;

        Renderer[] renderers = cellGameObject.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return cellGameObject.transform.position.y;

        Bounds combinedBounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            combinedBounds.Encapsulate(renderers[i].bounds);
        }

        return combinedBounds.max.y;
    }

    /// <summary>
    /// Gets the complete bounds of a container (useful for debugging or sizing UI elements).
    /// </summary>
    /// <param name="cellGameObject">The parent cell GameObject</param>
    /// <returns>Combined bounds in world space</returns>
    public static Bounds GetContainerBounds(GameObject cellGameObject)
    {
        if (cellGameObject == null) return new Bounds(Vector3.zero, Vector3.zero);

        Renderer[] renderers = cellGameObject.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) 
        {
            return new Bounds(cellGameObject.transform.position, Vector3.zero);
        }

        Bounds combinedBounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            combinedBounds.Encapsulate(renderers[i].bounds);
        }

        return combinedBounds;
    }
}
