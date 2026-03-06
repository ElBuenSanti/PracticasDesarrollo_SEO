using UnityEngine;

public class PatrolArea : MonoBehaviour
{
    [SerializeField] private float squareSize = 10f;

    public float SquareSize => squareSize;

    public Vector3 GetRandomPoint(float yLevel)
    {
        float halfSize = squareSize * 0.5f;

        float randomX = Random.Range(-halfSize, halfSize);
        float randomZ = Random.Range(-halfSize, halfSize);

        return new Vector3(
            transform.position.x + randomX,
            yLevel,
            transform.position.z + randomZ
        );
    }

    private void OnDrawGizmos()
    {
        float halfSize = squareSize / 2f;

        Vector3 center = transform.position;

        Vector3 topLeft = new Vector3(center.x - halfSize, center.y, center.z + halfSize);
        Vector3 topRight = new Vector3(center.x + halfSize, center.y, center.z + halfSize);
        Vector3 bottomLeft = new Vector3(center.x - halfSize, center.y, center.z - halfSize);
        Vector3 bottomRight = new Vector3(center.x + halfSize, center.y, center.z - halfSize);

        Gizmos.color = Color.cyan;

        Gizmos.DrawLine(topLeft, topRight);
        Gizmos.DrawLine(topRight, bottomRight);
        Gizmos.DrawLine(bottomRight, bottomLeft);
        Gizmos.DrawLine(bottomLeft, topLeft);
    }
}