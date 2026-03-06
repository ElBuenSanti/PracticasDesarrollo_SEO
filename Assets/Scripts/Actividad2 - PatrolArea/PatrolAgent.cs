using UnityEngine;

public class PatrolAgent : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float stoppingDistance = 0.15f;
    [SerializeField] private float rotationSpeed = 8f;

    private IPatrolPoint _pointProvider;
    private Vector3 _currentTarget;
    private bool _isInitialized;

    public void Initialize(IPatrolPoint pointProvider)
    {
        _pointProvider = pointProvider;
        _currentTarget = _pointProvider.GetNextPoint();
        _isInitialized = true;
    }

    private void Update()
    {
        if (!_isInitialized || _pointProvider == null)
            return;

        MoveToTarget();

        if (HasReachedTarget())
        {
            _currentTarget = _pointProvider.GetNextPoint();
        }
    }

    private void MoveToTarget()
    {
        Vector3 direction = _currentTarget - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.0001f)
            return;

        Vector3 moveDirection = direction.normalized;

        transform.position += moveDirection * speed * Time.deltaTime;

        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private bool HasReachedTarget()
    {
        Vector3 flatCurrentPosition = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 flatTargetPosition = new Vector3(_currentTarget.x, 0f, _currentTarget.z);

        return Vector3.Distance(flatCurrentPosition, flatTargetPosition) <= stoppingDistance;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(_currentTarget, 0.2f);
    }
}