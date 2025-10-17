using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils.Scale
{
    public class ScaleVector3: MonoBehaviour
    {
        [SerializeField]
        private Vector3 _factor = new Vector3(1,1,1);

        public enum TimeDeltaFactor
        {
            none, deltaTime, fixedDeltaTime
        }

        [SerializeField]
        [Tooltip("If you want to scale the value with Time.deltaTime/fixedDeltaTime")]
        private TimeDeltaFactor _timeDeltaFactor = TimeDeltaFactor.none;


        public UnityEvent<Vector3> OnScale;

        public void ScaleWithoutReturn(Vector3 value)
        {
            Scale(value);
        }

        public Vector3 Scale(Vector3 value)
        {
            Vector3 ret = new Vector3(value.x * _factor.x, value.y * _factor.y, value.z * _factor.z);

            if (_timeDeltaFactor == TimeDeltaFactor.fixedDeltaTime)
            {
                ret *= Time.fixedDeltaTime;
            }
            else if (_timeDeltaFactor == TimeDeltaFactor.deltaTime)
            {
                ret *= Time.deltaTime;
            }

            OnScale?.Invoke(ret);

            return ret;
        }
    }
}