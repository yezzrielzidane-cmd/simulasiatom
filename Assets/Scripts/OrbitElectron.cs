using UnityEngine;

public class OrbitElectron : MonoBehaviour
{
    public float radius = 2f;
    public float speed = 60f;
    public float startAngle = 0f;

    private float angle;

    void Start()
    {
        angle = startAngle;
    }

    void Update()
    {
        angle += speed * Time.deltaTime;

        float x = Mathf.Cos(angle * Mathf.Deg2Rad) * radius;
        float y = Mathf.Sin(angle * Mathf.Deg2Rad) * radius;

        transform.localPosition = new Vector3(x, y, 0f);
    }
}