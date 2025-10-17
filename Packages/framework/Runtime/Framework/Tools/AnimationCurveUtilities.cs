using System.Collections;
using UnityEngine;

namespace Framework.Tools
{
    public static class AnimationCurveUtilities
    {
        public static float ClampToAnimationCurveTime (this AnimationCurve curve, float time)
        {
            return Mathf.Clamp(time,
                curve.keys[0].time,
                curve.keys[curve.length - 1].time);
        }
        
    }
}