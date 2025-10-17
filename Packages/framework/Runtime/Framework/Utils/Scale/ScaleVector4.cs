using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils.Scale
{
    public class ScaleVector4: MonoBehaviour
    {
        [SerializeField]
        private Vector4 _factor = new Vector4(1,1,1,1);

        public enum TimeDeltaFactor
        {
            none, deltaTime, fixedDeltaTime
        }

        [SerializeField]
        [Tooltip("If you want to scale the value with Time.deltaTime/fixedDeltaTime")]
        private TimeDeltaFactor _timeDeltaFactor = TimeDeltaFactor.none;


        public UnityEvent<Vector4> OnScale;

        public void ScaleWithoutReturn(Vector4 value)
        {
            Scale(value);
        }

        public Vector4 Scale(Vector4 value)
        {
            Vector4 ret = new Vector4(value.x * _factor.x, value.y * _factor.y, value.z * _factor.z, value.w * _factor.w);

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