using System.Drawing;
using UnityEngine;

public class CheckCollision : MonoBehaviour
{
    [SerializeField] private GameObject[] figures;
    [SerializeField] private Grid grid;

    private GameObject[,,] gridObject;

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
                    Debug.Log(
                        figures[i].name + " colisiona con " +
                        figures[j].name
                    );

                    CheckGridCollision(a, b);
                }
            }
        }
    }
    private bool IsPointInside(Vector3 point, Collider modelCollider)
    {
        Ray ray = new Ray(point, Vector3.right);

        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            Mathf.Infinity
        );

        int intersections = 0;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider == modelCollider)
                intersections++;
        }

        return intersections % 2 == 1;
    }

    private void CheckGridCollision(AABB a, AABB b)
    {
        Collider colliderA = a.GetComponentInChildren<MeshCollider>();
        Collider colliderB = b.GetComponentInChildren<MeshCollider>();

        if (colliderA == null || colliderB == null)
            return;

        for (int i = 0; i < grid.GetSize(); i++)
        {
            for (int j = 0; j < grid.GetSize(); j++)
            {
                for (int k = 0; k < grid.GetSize(); k++)
                {
                    if (gridObject[i, j, k] == null)
                        continue;

                    Vector3 point = gridObject[i, j, k].transform.position;

                    bool insideA = IsPointInside(point, colliderA);
                    bool insideB = IsPointInside(point, colliderB);

                    if (insideA && insideB)
                    {
                        Debug.Log(
                            $"Colisión en grilla [{i}, {j}, {k}]"
                        );
                    }
                }
            }
        }
    }
}