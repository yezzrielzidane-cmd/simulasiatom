using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class OrbitRing : MonoBehaviour
{
    public float radius = 2f;
    public int segments = 120;
    public float lineWidth = 0.025f;

    void Start()
    {
        LineRenderer line = GetComponent<LineRenderer>();

        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = segments;

        line.startWidth = lineWidth;
        line.endWidth = lineWidth;

        line.startColor = Color.cyan;
        line.endColor = Color.cyan;

        Shader shader = Shader.Find("Sprites/Default");

        if (shader != null)
            line.material = new Material(shader);

        for (int i = 0; i < segments; i++)
        {
            float angle = i * 2f * Mathf.PI / segments;

            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;

            line.SetPosition(i, new Vector3(x, y, 0f));
        }
    }
}