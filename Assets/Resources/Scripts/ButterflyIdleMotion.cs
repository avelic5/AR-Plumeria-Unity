using UnityEngine;

public class ButterflyIdleMotion : MonoBehaviour
{
    [Header("Position (bobbing)")]
    public float amplitude = 0.02f;   // koliko se pomjera (npr. 0.02 = 2 cm u Unity metrima)
    public float frequency = 1.2f;    // brzina pomjeranja

    [Header("Rotation (optional)")]
    public bool rotateSlightly = true;
    public float rotationAmplitude = 3f; // stepeni
    public float rotationFrequency = 1.2f;

    private Vector3 startLocalPos;
    private Vector3 startLocalEuler;

    void Start()
    {
        startLocalPos = transform.localPosition;
        startLocalEuler = transform.localEulerAngles;
    }

    void Update()
    {
        float t = Time.time;

        // lagano gore-dolje
        float yOffset = Mathf.Sin(t * frequency) * amplitude;
        transform.localPosition = startLocalPos + new Vector3(0f, yOffset, 0f);

        // lagano njihanje/rotacija
        if (rotateSlightly)
        {
            float zRot = Mathf.Sin(t * rotationFrequency) * rotationAmplitude;
            transform.localEulerAngles = startLocalEuler + new Vector3(0f, 0f, zRot);
        }
    }
}
