using System.Collections.Generic;
using UnityEngine;
using static Framework.Area.Area;

namespace Framework.Area
{
    [AddComponentMenu("Framework/Area/OrderedPointListArea")]
    public class OrderedPointListArea : PointListArea, IOrderedNamedLocation
    {
        public enum OrderType
        {
            Loop,
            PingPong,
            OneShot
        }

        [Header("Ordered Behavior")]
        public OrderType PointListOrderType = OrderType.Loop;
        [SerializeField] bool _randomLocationIsOrdered = false;

        private bool _reversed = false;

        // only there to keep track locally for random spawn
        private string _currentLocation = string.Empty; 

        protected override void OnDisable()
        {
            base.OnDisable();

            _currentLocation = string.Empty;
        }

        public int GetIndex(string current)
        {
            if (_reversed)
            {
                for (int i = (Points.Count - 1); i >= 0 ; i--)
                {
                    if (Points[i].name == current)
                    {
                        return i;
                    }
                }
            } else
            {
                for (int i = 0; i < Points.Count; i++)
                {
                    if (Points[i].name == current)
                    {
                        return i;
                    }
                }
            }
            return -1;
        }

        public Location? GetNextLocation(string current)
        {
            return GetNearLocation(current, true);
        }

        public Location? GetPreviousLocation(string current)
        {
            return GetNearLocation(current, false);
        }

        public Location? GetNearLocation(string current, bool isNext)
        {
            if(!string.IsNullOrEmpty(current))
            {
                for(int i=0; i<Points.Count; i++)
                {
                    if(Points[i].name == current)
                    {
                        int nextIndex = isNext ? GetNextIndex(i) : GetPreviousIndex(i);

                        if (nextIndex == i || nextIndex < 0)
                            return null;
                        else
                            return GetLocation(Points[nextIndex]);
                    }
                }
            }
            return GetLocation(Points[0]);
        }


        public bool IsRightOrder(string firstLocation, string secondLocation)
        {
            Location? currentLocation = GetNamedLocation(firstLocation);
            while (currentLocation.HasValue)
            {
                Location? nextLocation = GetNextLocation(currentLocation.Value.Name);
                if (nextLocation.HasValue && nextLocation.Value.Name == secondLocation)
                {
                    return true;
                }
                currentLocation = nextLocation;
            }
            return false;
        }

        public int GetNextIndex (int index)
        {
            int nextIndex = index;
            switch (PointListOrderType)
            {
                case OrderType.PingPong:
                    {
                        nextIndex = _reversed ? index - 1 : index + 1;
                        if (nextIndex < 0 || nextIndex == Points.Count)
                        {
                            _reversed = !_reversed;
                            nextIndex = _reversed ? index - 1 : index + 1;
                        }
                    }
                    break;

                case OrderType.Loop:
                    {
                        nextIndex = (index + 1) % Points.Count;
                        break;
                    }

                default:
                case OrderType.OneShot:
                    {
                        nextIndex = (index + 1);
                        if (nextIndex == Points.Count)
                            return index;
                        break;
                    }
            }

            return nextIndex;
        }

        public int GetPreviousIndex(int index)
        {
            int previousIndex = index;
            switch (PointListOrderType)
            {
                case OrderType.PingPong:
                    {
                        previousIndex = _reversed ? index + 1 : index - 1;
                        if (previousIndex < 0 || previousIndex == Points.Count)
                        {
                            _reversed = !_reversed;
                            previousIndex = _reversed ? index + 1 : index - 1;
                        }
                    }
                    break;

                case OrderType.Loop:
                    {
                        previousIndex = (index - 1 + Points.Count) % Points.Count;
                        break;
                    }

                default:
                case OrderType.OneShot:
                    {
                        previousIndex = (index - 1);
                        break;
                    }
            }

            return previousIndex;
        }

        private Location GetLocation (Transform point)
        {
            return new Location(point.position, point.rotation, point.name);
        }

        public override Location GetRandomLocation()
        {
            if(_randomLocationIsOrdered)
            {
                Location? nextLocation = GetNextLocation(_currentLocation);
                if (nextLocation.HasValue)
                {
                    _currentLocation = nextLocation.Value.Name;
                    return nextLocation.Value;
                }
                else // TODO: we should be able to say an area cannot be subjected to any more spawn
                    return base.GetRandomLocation();
            }
            else
                return base.GetRandomLocation();
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("GameObject/Framework/Area/OrderedPointListArea", false, 0)]
        public static void CreateOrderedPointListArea()
        {
            GameObject newObj = Create();
            newObj.name = "OrderedPointListArea";
            newObj.AddComponent<OrderedPointListArea>();
            AutoAddAreaIntoAreaManagerIfInParents(newObj);
        }
#endif
    }
}