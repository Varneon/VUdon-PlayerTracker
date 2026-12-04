using UnityEngine;
using UnityEngine.Serialization;
using VRC.Dynamics;

namespace Varneon.VUdon.PlayerTracker
{
    [AddComponentMenu("VUdon/Player Tracker/Player Tracker VRCConstraint")]
    [ExcludeFromPreset]
    public class PlayerTrackerVRCConstraint : MonoBehaviour
    {
        public VRCConstraintBase Constraint;

        [FormerlySerializedAs("trackerType")]
        public TrackerTransformType TrackerType;

        [Range(0f, 1f)]
        public float Weight = 1f;
    }
}
