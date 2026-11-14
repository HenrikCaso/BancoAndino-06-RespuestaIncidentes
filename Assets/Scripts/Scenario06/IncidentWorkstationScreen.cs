using UnityEngine;

/// <summary>Connects an in-world analyst monitor to its incident in the training console.</summary>
[DisallowMultipleComponent]
public sealed class IncidentWorkstationScreen : MonoBehaviour
{
    [Min(0)] public int incidentIndex;
    public Renderer screenRenderer;

    MaterialPropertyBlock propertyBlock;

    public void SetFocused(bool focused)
    {
        if (screenRenderer == null)
            return;

        if (!focused)
        {
            screenRenderer.SetPropertyBlock(null);
            return;
        }

        if (propertyBlock == null)
            propertyBlock = new MaterialPropertyBlock();
        screenRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetColor("_EmissionColor", new Color(0.12f, 0.62f, 0.40f, 1f));
        screenRenderer.SetPropertyBlock(propertyBlock);
    }

    public void Interact()
    {
        var interfaceController = IncidentAppUI.SpatialInstance;
        if (interfaceController != null)
            interfaceController.OpenWorkstationConsole(incidentIndex);
    }
}
