using UnityEngine;
using UnityEngine.UIElements;

public class AABB : MonoBehaviour
{
    private Vector3 localCenter;
    private Vector3 localExtents;

    private Mesh mesh;
    private MeshRenderer meshRenderer;

    void Start()
    {
        // Calcular una sola vez en local space
        mesh = GetComponentInChildren<MeshFilter>().sharedMesh;
        meshRenderer = GetComponentInChildren<MeshRenderer>();
        Bounds localBounds = mesh.bounds;

        localCenter = localBounds.center;
        localExtents = localBounds.extents;
    }

    public Bounds GetWorldBounds()
    {
        Matrix4x4 localToWorld = transform.localToWorldMatrix;

        // Centro en mundo
        Vector3 worldCenter =
            localToWorld.MultiplyPoint3x4(localCenter);

        // Ejes transformados
        Vector3 right = localToWorld.GetColumn(0);
        Vector3 up = localToWorld.GetColumn(1);
        Vector3 forward = localToWorld.GetColumn(2);

        // Valores absolutos
        right = new Vector3(
            Mathf.Abs(right.x),
            Mathf.Abs(right.y),
            Mathf.Abs(right.z)
        );

        up = new Vector3(
            Mathf.Abs(up.x),
            Mathf.Abs(up.y),
            Mathf.Abs(up.z)
        );

        forward = new Vector3(
            Mathf.Abs(forward.x),
            Mathf.Abs(forward.y),
            Mathf.Abs(forward.z)
        );

        // Extents en mundo
        Vector3 worldExtents =
            right * localExtents.x +
            up * localExtents.y +
            forward * localExtents.z;

        return new Bounds(worldCenter, worldExtents * 2f);
    }

    private void OnDrawGizmos()
    {
        MeshFilter mf = GetComponentInChildren<MeshFilter>();

        if (mf == null || mf.sharedMesh == null)
            return;

        if (mesh == null)
        {
            mesh = mf.sharedMesh;
            localCenter = mesh.bounds.center;
            localExtents = mesh.bounds.extents;
        }

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(
            GetWorldBounds().center,
            GetWorldBounds().size
        );
    }
}
