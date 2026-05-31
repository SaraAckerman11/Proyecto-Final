using UnityEngine;

public class ProductFloatAnimation2 : MonoBehaviour
{
    // Variables: Contenedores de informacion. Palabras, letras, numeros, objetos

    public float floatAmplitude = 0.05f;
    public float floatSpeed = 1.2f;

    public float tiltAmplitude = 2f;
    public float tiltSpeed = 0.8f;

    private Vector3 _startPos;
    private float _offset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _startPos = transform.localPosition;
        _offset = Random.Range(0f, 2f * Mathf.PI);
    }

    // Update is called once per frame
    void Update()
    {
        float t = Time.time + _offset;

        // _startPos = Vector3(2, 3, 2)
        // Up = Vector3(0, 1, 0) * 0.05f * Mathf.Sin(1.2f * t)

        transform.localPosition =
            _startPos + Vector3.up * Mathf.Sin(floatSpeed * t) * floatAmplitude;

        float tiltX = Mathf.Sin(tiltSpeed * 0.7f) * tiltAmplitude;
        float tiltZ = Mathf.Cos(tiltSpeed) * tiltAmplitude * 0.5f;

        transform.localRotation = Quaternion.Euler(tiltX, 0f, tiltZ);
    }
}