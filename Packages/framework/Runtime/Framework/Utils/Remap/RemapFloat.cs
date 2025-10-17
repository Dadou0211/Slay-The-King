using UnityEngine;

namespace Framework.Utils.Remap
{
    public class RemapFloat : AbstractRemap<float>
    {
        public override float Remap(float value)
        {
            value = Mathf.Clamp(value, fromMin, fromMax);
            float remappedValue = toMin + (value - fromMin) * (toMax - toMin) / (fromMax - fromMin);
            remappedValue = Mathf.Clamp(remappedValue, toMin, toMax);
            OnRemap?.Invoke(remappedValue);
            return remappedValue;
        }
    }
}