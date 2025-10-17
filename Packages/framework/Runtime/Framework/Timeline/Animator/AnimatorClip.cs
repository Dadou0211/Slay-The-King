using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.Timeline.Animator
{
    [Serializable]
    public class AnimatorClip : PlayableAsset
    {
        [SerializeField] string _parameterName = String.Empty;
        [SerializeField] AnimatorControllerParameterType _parameterType = AnimatorControllerParameterType.Bool;
        [SerializeField] bool _applyOnlyOnce = false;
        [SerializeField] float _floatParameterValue = 0f;
        [SerializeField] bool _boolParameterValue = false;
        [SerializeField] int _intParameterValue = 0;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            ScriptPlayable<AnimatorBehaviour> playable = ScriptPlayable<AnimatorBehaviour>.Create(graph);
            var animatorBehaviour = playable.GetBehaviour();
            animatorBehaviour.ParameterName = _parameterName;
            animatorBehaviour.ParameterType = _parameterType;
            animatorBehaviour.ApplyOnlyOnce = _applyOnlyOnce;
            animatorBehaviour.FloatParameterValue = _floatParameterValue;
            animatorBehaviour.BoolParameterValue = _boolParameterValue;
            animatorBehaviour.IntParameterValue = _intParameterValue;
            return playable;
        }
    }

}
