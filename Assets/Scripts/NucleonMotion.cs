using UnityEngine;

public class NucleonMotion : MonoBehaviour
{
    private Vector3 startPosition;

    public float amplitude = 0.04f;
    public float speed = 2f;

    private float randomOffset;

    void Start()
    {
        startPosition = transform.localPosition;
        randomOffset = Random.Range(0f, 10f);
    }

    void Update()
    {
        float x = Mathf.Sin(Time.time * speed + randomOffset);
        float y = Mathf.Cos(Time.time * speed + randomOffset);

        transform.localPosition = startPosition +
            new Vector3(x, y, 0) * amplitude;
    }
}