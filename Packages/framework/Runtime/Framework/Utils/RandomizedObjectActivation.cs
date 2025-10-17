using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Utils
{
    public class RandomizedObjectActivation : MonoBehaviour
    {
        [SerializeField] List<GameObject> _gameObjects;
        [SerializeField] bool _applyOnEnable = false;

        private GameObject _currentlyActiveObject;

        private void OnEnable()
        {
            if (_applyOnEnable) ActivateRandomly();
        }

        public void ActivateRandomly ()
        {
            if (_gameObjects.Count == 0) return;

            if(_currentlyActiveObject != null)
            {
                _currentlyActiveObject.SetActive(false);
            }

            int index = Random.Range(0, _gameObjects.Count);
            _currentlyActiveObject = _gameObjects[index];
            _currentlyActiveObject.SetActive(true);
        }
        
    }
}