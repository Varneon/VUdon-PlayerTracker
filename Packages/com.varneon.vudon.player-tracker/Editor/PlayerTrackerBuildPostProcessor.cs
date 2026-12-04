using JetBrains.Annotations;
using System.Linq;
using UnityEditor.Callbacks;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;
using UnityEngine;

namespace Varneon.VUdon.PlayerTracker.Editor
{
    public static class PlayerTrackerBuildPostProcessor
    {
        [UsedImplicitly]
        [PostProcessScene(-1)]
        private static void PostProcessPlayerTrackerOnBuild()
        {
            GameObject[] sceneRoots = SceneManager.GetActiveScene().GetRootGameObjects();

            PlayerTracker playerTracker = sceneRoots.SelectMany(r => r.GetComponentsInChildren<PlayerTracker>(true)).FirstOrDefault();

            if (playerTracker == null) { return; }

            foreach (PlayerTrackerConstraint constraint in sceneRoots.SelectMany(r => r.GetComponentsInChildren<PlayerTrackerConstraint>(true)))
            {
                if (constraint.Constraint == null)
                {
                    Debug.LogError("[<color=#ABC>VUdon</color>][<color=#FF9600>PlayerTracker</color>] Constraint hasn't been assigned to PlayerTrackerConstraint!", constraint.gameObject);

                    Object.DestroyImmediate(constraint);

                    continue;
                }

                if (!playerTracker.TryGetTracker(constraint.TrackerType, out Transform tracker))
                {
                    Debug.LogErrorFormat(constraint.gameObject, "[<color=#ABC>VUdon</color>][<color=#FF9600>PlayerTracker</color>] Unable to get tracker of type '<color=#FEDCBA>{0}</color>' from PlayerTracker!", constraint.TrackerType);

                    Object.DestroyImmediate(constraint);

                    continue;
                }

                constraint.Constraint.AddSource(new ConstraintSource() { sourceTransform = tracker, weight = constraint.Weight });

                Object.DestroyImmediate(constraint);
            }

            foreach (PlayerTrackerVRCConstraint constraint in sceneRoots.SelectMany(r => r.GetComponentsInChildren<PlayerTrackerVRCConstraint>(true)))
            {
                if (constraint.Constraint == null)
                {
                    Debug.LogError("[<color=#ABC>VUdon</color>][<color=#FF9600>PlayerTracker</color>] Constraint hasn't been assigned to PlayerTrackerVRCConstraint!", constraint.gameObject);

                    Object.DestroyImmediate(constraint);

                    continue;
                }

                if (!playerTracker.TryGetTracker(constraint.TrackerType, out Transform tracker))
                {
                    Debug.LogErrorFormat(constraint.gameObject, "[<color=#ABC>VUdon</color>][<color=#FF9600>PlayerTracker</color>] Unable to get tracker of type '<color=#FEDCBA>{0}</color>' from PlayerTracker!", constraint.TrackerType);

                    Object.DestroyImmediate(constraint);

                    continue;
                }

                constraint.Constraint.Sources.Add(new VRC.Dynamics.VRCConstraintSource(tracker, constraint.Weight));

                Object.DestroyImmediate(constraint);
            }

            foreach (PlayerTrackerParentOnBuild constraint in sceneRoots.SelectMany(r => r.GetComponentsInChildren<PlayerTrackerParentOnBuild>(true)))
            {
                if (!playerTracker.TryGetTracker(constraint.Tracker, out Transform tracker))
                {
                    Debug.LogErrorFormat(constraint.gameObject, "[<color=#ABC>VUdon</color>][<color=#FF9600>PlayerTracker</color>] Unable to get tracker of type '<color=#FEDCBA>{0}</color>' from PlayerTracker!", constraint.Tracker);

                    Object.DestroyImmediate(constraint);

                    continue;
                }

                constraint.transform.parent = tracker;

                constraint.transform.localPosition = constraint.LocalPosition;

                constraint.transform.localEulerAngles = constraint.LocalRotation;

                Object.DestroyImmediate(constraint);
            }
        }
    }
}
