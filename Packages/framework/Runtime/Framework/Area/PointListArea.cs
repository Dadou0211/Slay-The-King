using System.Collections.Generic;
using UnityEngine;
using static Framework.Area.Area;

namespace Framework.Area
{
    [AddComponentMenu("Framework/Area/PointListArea")]
    public class PointListArea : Area, INamedLocation
    {
        [Header("Properties")]
        [UnityEngine.Serialization.FormerlySerializedAs("points")]
        [SerializeField]
        private List<Transform> _points = new();

        public List<Transform> Points { get { return _points; } }

        public override string GetName()
        {
            return name;
        }

        public override Location GetRandomLocation()
        {
            int randomIndex = Randomizer.Range(0, _points.Count);
            var randomizedTransform = _points[randomIndex];
            return new Location(randomizedTransform.position, randomizedTransform.rotation, randomizedTransform.name);
        }

        public Location? GetNamedLocation(string name)
        {
            foreach (var onePoint in Points)
            {
                if (onePoint.name == name)
                {
                    return new Location(onePoint.position, onePoint.rotation, onePoint.name);
                }
            }
            return null;
        }

        public List<Location> GetAllLocations()
        {
            List<Location> locations = new List<Location>();
            foreach (var onePoint in Points)
            {
                locations.Add(new Location(onePoint.position, onePoint.rotation, onePoint.name));
            }
            return locations;
        }

        public bool LocationExists(string name)
        {
            foreach (var onePoint in Points)
            {
                if (onePoint.name == name)
                {
                    return true;
                }
            }
            return false;
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("GameObject/Framework/Area/PointListArea", false, 0)]
        public static void CreatePointListArea()
        {
            GameObject newObj = Create();
            newObj.name = "PointListArea";
            newObj.AddComponent<PointListArea>();
            AutoAddAreaIntoAreaManagerIfInParents(newObj);
        }
#endif
    }
}