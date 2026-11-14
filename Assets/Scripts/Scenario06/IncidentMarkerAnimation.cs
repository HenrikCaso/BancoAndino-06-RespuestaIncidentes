using UnityEngine;

public sealed class IncidentMarkerAnimation : MonoBehaviour
{
    public float rotationSpeed = 55f;
    public float bobAmplitude = 0.004f;
    public float bobFrequency = 2.2f;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
        var position = startPosition;
        position.y += Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;
        transform.localPosition = position;
    }
}
