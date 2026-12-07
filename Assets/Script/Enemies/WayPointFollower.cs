//COUSIN Pierre
using UnityEngine;



    public class WayPointFollower : MonoBehaviour
    {
        private const int FIRST_WAYPOINT_INDEX = 0;

        [SerializeField] private WaypointPath _waypointPath;

        private Enm_Data _enemyData;

        
        private int _nextWayPointIndex;
        private int _waypointCount;
        public int NextWayPointIndex => _nextWayPointIndex;

    [Header("Orientation")]
    [SerializeField] private Transform _visual;
    [SerializeField] private float _rotationSpeed = 10f;

    private Quaternion _visualRotationOffset;


    private void Awake()
    {
        if (_visual != null)
        {
            
            _visualRotationOffset = _visual.localRotation;
        }
    }

    private void Start()
        {
           
            WayPoint firstWayPoint = _waypointPath.GetWayPoint(FIRST_WAYPOINT_INDEX);
            transform.position = firstWayPoint.transform.position;

            // Setup data
            _nextWayPointIndex = FIRST_WAYPOINT_INDEX + 1;
            _waypointCount = _waypointPath.GetWaypointCount();
        }

        public void SetEnemyData(Enm_Data enemyData)
        {
            _enemyData = enemyData;
        }

        private void Update()
        {
            Vector3 nextWaypointPosition = _waypointPath.GetWayPoint(_nextWayPointIndex).transform.position;

            MoveAtNextWayPoint(nextWaypointPosition);

            if (IsAtWaypoint(nextWaypointPosition))
            {
                _nextWayPointIndex++;
            }

            
            if (_nextWayPointIndex >= _waypointCount)
            {
                Destroy(this.gameObject);
            }
        }

       

        private bool IsAtWaypoint(Vector3 nextWaypointPosition)
        {
            Vector2 selfPosition = new Vector2(transform.position.x, transform.position.z);
            Vector2 wayPointPosition = new Vector2(nextWaypointPosition.x, nextWaypointPosition.z);

            return Vector2.Distance(selfPosition, wayPointPosition) < _enemyData.DistanceToStop;
        }

        public void SetPath(WaypointPath waypointPath)
        {
            _waypointPath = waypointPath;
        }
        public float DistanceToNextWaypoint()
        {
            if (_waypointPath == null || _nextWayPointIndex >= _waypointCount)
                return 0f;

            Vector3 next = _waypointPath.GetWayPoint(_nextWayPointIndex).transform.position;
            Vector2 self = new Vector2(transform.position.x, transform.position.z);
            Vector2 wp = new Vector2(next.x, next.z);
            return Vector2.Distance(self, wp);
        }

    private void MoveAtNextWayPoint(Vector3 nextWaypointPosition)
    {
        Vector3 direction = nextWaypointPosition - transform.position;
        Vector3 normalizedDirection = direction.normalized;
        transform.position += normalizedDirection * (_enemyData.Speed * Time.deltaTime);

        RotateVisual(direction);
    }

    private void RotateVisual(Vector3 direction)
    {
        if (_visual == null) return;

        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;

        
        Quaternion targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up) * _visualRotationOffset;
        _visual.rotation = Quaternion.Slerp(_visual.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
    }
}

