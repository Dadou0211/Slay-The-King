using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils.Scale
{
    public class ScaleFloat: MonoBehaviour
    {
        [SerializeField]
        private float _factor = 1f;

        public enum TimeDeltaFactor
        {
            none, deltaTime, fixedDeltaTime
        }

        [SerializeField]
        [Tooltip("If you want to scale the value with Time.deltaTime/fixedDeltaTime")]
        private TimeDeltaFactor _timeDeltaFactor = TimeDeltaFactor.none;


        public UnityEvent<float> OnScale;

        public void ScaleWithoutReturn(float value)
        {
            Scale(value);
        }

        public float Scale(float value)
        {
            float ret = value * _factor;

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