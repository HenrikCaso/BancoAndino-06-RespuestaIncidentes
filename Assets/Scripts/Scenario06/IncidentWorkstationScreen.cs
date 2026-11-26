using UnityEngine;

/// <summary>Connects an in-world analyst monitor to its incident in the training console.</summary>
[DisallowMultipleComponent]
public sealed class IncidentWorkstationScreen : MonoBehaviour
{
    [Min(0)] public int incidentIndex;
    public Renderer screenRenderer;
    public Renderer focusRenderer;
    [TextArea] public string interactionPrompt = "Abrir estación de respuesta";

    MaterialPropertyBlock propertyBlock;

    Renderer FocusTarget => focusRenderer != null ? focusRenderer : screenRenderer;

    public void SetFocused(bool focused)
    {
        var target = FocusTarget;
        if (target == null)
            return;

        if (!focused)
        {
            target.SetPropertyBlock(null);
            return;
        }

        if (propertyBlock == null)
            propertyBlock = new MaterialPropertyBlock();
        target.GetPropertyBlock(propertyBlock);
        propertyBlock.SetColor("_EmissionColor", new Color(0.12f, 0.62f, 0.40f, 1f));
        target.SetPropertyBlock(propertyBlock);
    }

    public void Interact()
    {
        var interfaceController = IncidentAppUI.SpatialInstance;
        if (interfaceController != null)
            interfaceController.OpenWorkstationConsole(incidentIndex, interactionPrompt);
    }
}
