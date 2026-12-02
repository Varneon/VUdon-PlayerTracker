using Varneon.VUdon.PlayerTracker.Abstract;

namespace Varneon.VUdon.PlayerTracker
{
    /// <summary>
    /// Type of tracker used by <see cref="InteractTracker"/>, <see cref="TouchReceiver"/> detects the type of the tracker.
    /// </summary>
    /// <remarks>
    /// NOTE: This is different from <see cref="TrackerTransformType"/> used by <see cref="ConfigurablePlayerTracker"/> for supported types of tracking Transforms
    /// </remarks>
    public enum TrackerType
    {
        Head,
        HandLeft,
        HandRight,
        IndexFingerLeft,
        IndexFingerRight,
        Hips,
        FootLeft,
        FootRight,
        ToesLeft,
        ToesRight,
        ElbowLeft,
        ElbowRight,
        KneeLeft,
        KneeRight
    }
}
