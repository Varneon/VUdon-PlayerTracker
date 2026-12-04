using UnityEngine;

namespace Varneon.VUdon.PlayerTracker
{
    [AddComponentMenu("VUdon/Player Tracker/Player Tracker Parent On Build")]
    [DisallowMultipleComponent]
    [ExcludeFromPreset]
    public class PlayerTrackerParentOnBuild : MonoBehaviour
    {
        public TrackerTransformType Tracker;

        public Vector3 LocalPosition;

        public Vector3 LocalRotation;
    }
}
