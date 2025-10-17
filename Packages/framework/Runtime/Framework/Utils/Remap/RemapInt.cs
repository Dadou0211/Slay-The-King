using UnityEngine;

namespace Framework.Utils.Remap
{
    public class RemapInt : AbstractRemap<int>
    {
        public override int Remap(int value)
        {
            value = Mathf.Clamp(value, fromMin, fromMax);
            float remappedValue = (float)toMin + (float)(value - fromMin) * (float)(toMax - toMin) / (float)(fromMax - fromMin);
            int remappedValueInt = Mathf.RoundToInt(remappedValue);
            remappedValueInt = Mathf.Clamp(remappedValueInt, toMin, toMax);
            OnRemap?.Invoke(remappedValueInt);
            return remappedValueInt;
        }
    }
}