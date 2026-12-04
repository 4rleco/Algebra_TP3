using System.Drawing;
using UnityEngine;

public class CheckCollision : MonoBehaviour
{
    [SerializeField] private GameObject[] figures;
    [SerializeField] private Grid grid;

    private GameObject[,,] gridObject;

    private float epsilon = 0.000001f;

    private void Start()
    {
        gridObject = grid.GetGrid();
    }

    private void Update()
    {
        CheckAABBCollisions();
    }

    private void CheckAABBCollisions()
    {
        for (int i = 0; i < figures.Length; i++)
        {
            for (int j = i + 1; j < figures.Length; j++)
            {
                AABB a = figures[i].GetComponent<AABB>();
                AABB b = figures[j].GetComponent<AABB>();

                if (a == null || b == null)
                    continue;

                Bounds boundsA = a.GetWorldBounds();
                Bounds boundsB = b.GetWorldBounds();

                if (boundsA.Intersects(boundsB))
                {
                    Debug.Log(figures[i].name + " colisiona con " + figures[j].name);

                    CheckGridCollision(a, b);
                }
            }
        }
    }

    private void CheckGridCollision(AABB a, AABB b)
    {
        MeshFilter meshA = a.GetComponentInChildren<MeshFilter>();
        MeshFilter meshB = b.GetComponentInChildren<MeshFilter>();

        if (meshA == null || meshB == null)
            return;

        for (int i = 0; i < grid.GetSize(); i++)
        {
            for (int j = 0; j < grid.GetSize(); j++)
            {
                for (int k = 0; k < grid.GetSize(); k++)
                {
                    Vector3 point = gridObject[i, j, k].transform.position;

                    bool insideA = IsPointInside(point, meshA);
                    bool insideB = IsPointInside(point, meshB);

                    if (insideA && insideB)
                    {
                        Debug.Log($"¡COLISIÓN! Punto compartido [{i}, {j}, {k}]");

                        return;
                    }
                }
            }
        }
    }

    private bool IsPointInside(Vector3 point, MeshFilter meshFilter)
    {
        Vector3 direction = new Vector3(1f, 0.371f, 0.529f).normalized;

        int intersections = 0;

        int[] triangles = meshFilter.sharedMesh.triangles;
        Vector3[] vertices = meshFilter.sharedMesh.vertices;

        Matrix4x4 localToWorld = meshFilter.transform.localToWorldMatrix;

        for (int i = 0; i < triangles.Length; i += 3)
        {
            Vector3 v0 = localToWorld.MultiplyPoint3x4(vertices[triangles[i]]);
            Vector3 v1 = localToWorld.MultiplyPoint3x4(vertices[triangles[i + 1]]);
            Vector3 v2 = localToWorld.MultiplyPoint3x4(vertices[triangles[i + 2]]);

            if (RayIntersectsTriangle(point, direction, v0, v1, v2))
            {
                intersections++;
            }
        }

        return intersections % 2 != 0;
    }

    private bool RayIntersectsTriangle(Vector3 origin, Vector3 direction, Vector3 v0, Vector3 v1, Vector3 v2)
    {
        Vector3 edge1 = v1 - v0;
        Vector3 edge2 = v2 - v0;

        Vector3 h = Vector3.Cross(direction, edge2);

        float a = Vector3.Dot(edge1, h);

        if (Mathf.Abs(a) < epsilon)
            return false;

        float f = 1f / a;

        Vector3 s = origin - v0;

        float u = f * Vector3.Dot(s, h);

        if (u < 0f || u > 1f)
            return false;

        Vector3 q = Vector3.Cross(s, edge1);

        float v = f * Vector3.Dot(direction, q);

        if (v < 0f || u + v > 1f)
            return false;

        float t = f * Vector3.Dot(edge2, q);

        return t > epsilon;
    }
}