using UnityEngine;
using UnityEngine.AI;

namespace Framework.Area
{
    public abstract class RandomizedArea : Area
    {
        [Header("Rotation")]
        [UnityEngine.Serialization.FormerlySerializedAs("orientation")]
        [SerializeField]
        private Orientation _orientation = Orientation.Fixed;

        [UnityEngine.Serialization.FormerlySerializedAs("fixedRotation")]
        [SerializeField]
        private Vector3 _fixedRotation = Vector3.zero;

        [UnityEngine.Serialization.FormerlySerializedAs("randomizedRotationX")]
        [SerializeField]
        private Vector2 _randomizedRotationX = new(0f, 360f);

        [UnityEngine.Serialization.FormerlySerializedAs("randomizedRotationY")]
        [SerializeField]
        private Vector2 _randomizedRotationY = new(0f, 360f);

        [UnityEngine.Serialization.FormerlySerializedAs("randomizedRotationZ")]
        [SerializeField]
        private Vector2 _randomizedRotationZ = new(0f, 360f);

        [Header("Stick to the Ground")]
        [UnityEngine.Serialization.FormerlySerializedAs("stickyMethod")]
        [SerializeField]
        private StickyMethod _stickyMethod = StickyMethod.None;

        [UnityEngine.Serialization.FormerlySerializedAs("layerMask")]
        [SerializeField]
        private LayerMask _layerMask = Physics.AllLayers;

        [UnityEngine.Serialization.FormerlySerializedAs("navMeshAreaMask")]
        [SerializeField]
        private int _navMeshAreaMask = NavMesh.AllAreas;

        [UnityEngine.Serialization.FormerlySerializedAs("alignYWithGround")]
        [SerializeField]
        private bool _alignYWithGround = false;

        private const int MAX_STICK_TRIAL_COUNT = 10;

        public override string GetName()
        {
            return name;
        }

        public override Location GetRandomLocation()
        {
            Quaternion rot = Quaternion.identity;

            switch (_orientation)
            {
                case Orientation.Fixed:
                    rot = Quaternion.Euler(_fixedRotation);
                    break;
                case Orientation.Randomized:
                    float randomRotX = Randomizer.Range(_randomizedRotationX.x, _randomizedRotationX.y);
                    float randomRotY = Randomizer.Range(_randomizedRotationY.x, _randomizedRotationY.y);
                    float randomRotZ = Randomizer.Range(_randomizedRotationZ.x, _randomizedRotationZ.y);
                    rot = Quaternion.Euler(randomRotX, randomRotY, randomRotZ);
                    break;
                case Orientation.SameAsArea:
                    rot = transform.rotation;
                    break;
            }

            Vector3 pos = GetRandomPointInArea();

            int candidateIndex = 0;
            Location candidateLocation = new(pos, rot, name);
            while(!StickPointToGround(ref candidateLocation))
            {
                if(candidateIndex < MAX_STICK_TRIAL_COUNT)
                {
                    candidateLocation.Position = GetRandomPointInArea();
                    candidateIndex++;
                }
                else
                {
                    Debug.LogWarning("[RandomizedArea] Random location couldn't be stuck to the ground");
                    candidateLocation = new(pos, rot, name);
                    break;
                }
            }
            
            return candidateLocation;
        }

        private bool StickPointToGround (ref Location location)
        {
            switch (_stickyMethod)
            {
                default:
                case StickyMethod.None: 
                    return true;

                case StickyMethod.Collider:
                    if (Physics.Raycast(location.Position, transform.TransformDirection(-Vector3.up), out RaycastHit hit, Mathf.Infinity, _layerMask))
                    {
                        location.Position = hit.point;
                        if (_alignYWithGround)
                        {
                            Vector3 normal = hit.normal;
                            location.Rotation = GetRotationFromNormal(normal);
                        }
                        return true;
                    }
                    else
                        return false;

                case StickyMethod.Navmesh:
                    if (NavMesh.SamplePosition(location.Position, out NavMeshHit hitNavmesh, Mathf.Infinity, 1 << _navMeshAreaMask))
                    {
                        location.Position = hitNavmesh.position;
                        if (_alignYWithGround)
                        {
                            Vector3 normal = Vector3.up;//hitNavmesh.normal; // From Unity doc: It is always (0,0,0) :/
                            if (Physics.Raycast(location.Position + Vector3.up, Vector3.down, out RaycastHit hitToFixNormal, 2f, _layerMask))
                            {
                                normal = hitToFixNormal.normal;
                            }
                            location.Rotation = GetRotationFromNormal(normal);
                        }
                        return true;
                    }
                    else
                    {
                        return false;
                    }  
            }
        }

        private Quaternion GetRotationFromNormal(Vector3 normal)
        {
            Quaternion rot;
            Vector3 forward = transform.forward;
            if (_orientation == Orientation.Randomized)
            {
                forward = Randomizer.Random3dDirection();
            }
            Vector3 tangent = Vector3.ProjectOnPlane(forward, normal).normalized;
            rot = Quaternion.LookRotation(tangent, normal);
            return rot;
        }

        public abstract Vector3 GetRandomPointInArea();

        public enum StickyMethod { None, Collider, Navmesh }

        public enum Orientation { Fixed, Randomized, SameAsArea }
    }
}