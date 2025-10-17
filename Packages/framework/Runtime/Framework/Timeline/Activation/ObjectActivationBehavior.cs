
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.Timeline.Activation
{
    public class ObjectActivationBehavior : PlayableBehaviour
    {
        [SerializeField]
        private bool _activationStatusToApply;

        public bool ActivationStatusToApply { get { return _activationStatusToApply;  } set { _activationStatusToApply = value; } }

        [SerializeField]
        private bool _maintainActivationStatus;

        public bool MaintainActivationStatus { get { return _maintainActivationStatus; } set { _maintainActivationStatus = value; } }

        private bool _hasBeenApplied = false;

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            GameObject objectToActivate = playerData as GameObject;
            if (objectToActivate != null && (!_hasBeenApplied || _maintainActivationStatus))
            {
                if (objectToActivate.activeSelf != _activationStatusToApply)
                {
                    objectToActivate.SetActive(_activationStatusToApply);
                }

                _hasBeenApplied = true;
            }
        }
    }
}
