using UnityEngine.Events;
using UnityEngine;

namespace Framework.Core
{
    [AddComponentMenu("Framework/Core/Action")]
    public class Action : MonoBehaviour
    {
        [UnityEngine.Serialization.FormerlySerializedAs("PlayOnStart")]
        [SerializeField]
        private bool _playOnStart = false;

        [UnityEngine.Serialization.FormerlySerializedAs("Delay")]
        [SerializeField]
        private float _delay = 0;

        [UnityEngine.Serialization.FormerlySerializedAs("OnAct")]
        [SerializeField]
        private UnityEvent<System.Object> _onAct;

        private System.Object _param = null;

        private float _timeBeforeAct = -1;

        private bool _locked = false;

        private void Start()
        {
            if (_playOnStart)
            {
                DelayedAct(_delay);
            }
        }

        public void Act()
        {
            SetParam(null);
            DelayedAct(0);
        }

        public void ActWithDelay()
        {
            SetParam(null);
            DelayedAct(_delay);
        }

        public void ActRelay_UnityObject(Object param)
        {
            ActRelay(param);
        }

        public void ActRelay(System.Object obj)
        {
            SetParam(obj);
            DelayedAct(0);
        }

        public void ActRelayWithDelay_UnityObject(Object param)
        {
            ActRelayWithDelay(param);
        }

        public void ActRelayWithDelay(System.Object obj)
        {
            SetParam(obj);
            DelayedAct(_delay);
        }


        public void DelayedAct(float delay)
        {           
            if (_onAct != null)
            {
                if (delay > 0)
                {
                    _timeBeforeAct = delay;
                }
                else if (!_locked)
                {
                    _onAct.Invoke(_param);
                }
            }
        }

        public void Lock()
        {
            _locked = true;
        }

        public void Unlock()
        {
            _locked = false;
        }

        public bool IsLocked()
        {
            return _locked;
        }

        private void Update()
        {
            if (_timeBeforeAct > 0)
            {
                _timeBeforeAct -= Time.deltaTime;
                if (_timeBeforeAct <= 0)
                {
                    _timeBeforeAct = -1;
                    if (_onAct != null && !_locked)
                    {
                        _onAct.Invoke(_param);
                    }
                }
            }
        }

        public void ResetTime()
        {
            _timeBeforeAct = _delay;
        }

        public void Cancel()
        {
            _timeBeforeAct = -1;
        }

        public void SetParam_UnityObject(Object param)
        {
            SetParam(param);
        }

        public void SetParam(System.Object param)
        {
            _param = param;
        }

        public System.Object GetParam()
        {
            return _param;
        }

#if UNITY_EDITOR
        [UnityEditor.CustomEditor(typeof(Action))]
        public class ActionEditor : UnityEditor.Editor
        {
            public override void OnInspectorGUI()
            {
                DrawDefaultInspector();

                if (Application.isPlaying)
                {
                    Action action = (Action)target;
                    if (GUILayout.Button("Act"))
                    {
                        action.Act();
                    }
                }
            }
        }
#endif
    }
}