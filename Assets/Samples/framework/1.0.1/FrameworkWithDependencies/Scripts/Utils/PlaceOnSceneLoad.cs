using Framework.Area;
using Framework.Tools;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.WithDependencies.Utils
{
    public class PlaceOnSceneLoad : MonoBehaviour
    {
        public enum AreaSelectionMethod
        {
            First,
            Random
        }

        public enum PlacementType
        {
            Center,
            Random
        }

#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField] ScriptableObjectArchitecture.StringGameEvent _sceneLoaded;
#endif
        [SerializeField] List<string> _viablePlacementAreaNames = new List<string>();
        [SerializeField] AreaSelectionMethod _areaSelectionMethod = AreaSelectionMethod.First;
        [SerializeField] int _placementRandomSeed = -1;
        [SerializeField] PlacementType _areaPlacementType = PlacementType.Center;
        [SerializeField] Vector3 _areaPlacementOffset = Vector3.zero;

        private AreaManager _areaManager;
        private List<Area.Area> _placementAreas = new List<Area.Area>();
        private Randomizer _randomizer;

        private void Awake()
        {
            if(_placementRandomSeed < 0)
                _randomizer = new Randomizer(); 
            else
                _randomizer = new Randomizer(_placementRandomSeed);
        }

        private void OnEnable()
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            _sceneLoaded.AddListener(OnSceneLoaded);
#endif
        }

        private void OnDisable ()
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            _sceneLoaded.RemoveListener(OnSceneLoaded);
#endif
        }

        private void OnSceneLoaded (string scene)
        {
            _areaManager = FindObjectOfType<AreaManager>();
            if(_areaManager != null)
            {
                _placementAreas.Clear();

                for (int i = 0; i < _viablePlacementAreaNames.Count; i++)
                {
                    Area.Area candidatePlacementArea = _areaManager.GetArea(_viablePlacementAreaNames[i]);
                    if (candidatePlacementArea != null)
                        _placementAreas.Add(candidatePlacementArea);
                }

                if (_placementAreas.Count < 1)
                    PlaceAtOrigin();
                else
                {
                    switch (_areaSelectionMethod)
                    {
                        case AreaSelectionMethod.First: PlaceAtArea(_placementAreas[0]); break;
                        case AreaSelectionMethod.Random: PlaceAtArea(_placementAreas[_randomizer.Range(0, _placementAreas.Count)]); break;
                    }
                }
            }
            else
            {
                PlaceAtOrigin();
            }
        }

        private void PlaceAtOrigin ()
        {
            transform.position = _areaPlacementOffset;
            transform.rotation = Quaternion.identity;
        }

        private void PlaceAtArea (Area.Area area)
        {
            switch(_areaPlacementType)
            {
                case PlacementType.Center: 
                    transform.position = area.transform.position + _areaPlacementOffset;
                    transform.rotation = area.transform.rotation;
                    break;

                case PlacementType.Random:
                    Area.Area.Location randomLocation = area.GetRandomLocation();
                    transform.position = randomLocation.Position + _areaPlacementOffset;
                    transform.rotation = randomLocation.Rotation;
                    break;
            }
        }
    }
}
