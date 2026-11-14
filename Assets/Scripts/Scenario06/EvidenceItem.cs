using UnityEngine;

public sealed class EvidenceItem : MonoBehaviour
{
    public string evidenceId;
    public string evidenceLabel;

    bool collected;

    public void Collect()
    {
        if (collected || string.IsNullOrWhiteSpace(evidenceId))
            return;

        collected = true;
        if (GameManager.I != null)
            GameManager.I.RegisterEvidence(evidenceId);
    }
}
