using UnityEngine;
using UnityEngine.Serialization;
using VRC.Dynamics;

namespace Varneon.VUdon.PlayerTracker
{
    [AddComponentMenu("VUdon/Player Tracker/Configurable Player Tracker VRCConstraint")]
    [ExcludeFromPreset]
    public class ConfigurablePlayerTrackerVRCConstraint : MonoBehaviour
    {
        public VRCConstraintBase Constraint;

        [FormerlySerializedAs("trackerType")]
        public TrackerTransformType TrackerType;

        [Range(0f, 1f)]
        public float Weight = 1f;
    }
}
