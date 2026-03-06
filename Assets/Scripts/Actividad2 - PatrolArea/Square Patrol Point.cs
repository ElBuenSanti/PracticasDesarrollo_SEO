using UnityEngine;

public class SquarePatrolPoint : IPatrolPoint
{
    private Transform areaCenter;
    private float halfSize;
    private float yLevel;

    public SquarePatrolPoint(Transform areaCenter, float squareSize, float yLevel)
    {
        this.areaCenter = areaCenter;
        this.halfSize = squareSize * 0.5f;
        this.yLevel = yLevel;
    }

    public Vector3 GetNextPoint()
    {
        float randomX = Random.Range(-halfSize, halfSize);
        float randomZ = Random.Range(-halfSize, halfSize);

        Vector3 center = areaCenter.position;

        Vector3 randomPoint = new Vector3(
            center.x + randomX,
            yLevel,
            center.z + randomZ
        );

        return randomPoint;
    }
}