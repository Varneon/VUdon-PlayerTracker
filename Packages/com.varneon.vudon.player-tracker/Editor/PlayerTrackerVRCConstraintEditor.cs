using UnityEditor;
using UnityEngine;

namespace Varneon.VUdon.PlayerTracker.Editor
{
    [CustomEditor(typeof(PlayerTrackerVRCConstraint))]
    public class PlayerTrackerVRCConstraintEditor : UnityEditor.Editor
    {
        private static GUIContent helpBoxContent, assignTrackerButtonContent;

        private void OnEnable()
        {
            helpBoxContent = new GUIContent("The VRCConstraintBase assigned to this Component will have the selected player tracker Transform assigned as a target on build.", EditorGUIUtility.IconContent("d_console.infoicon").image, "Useful for allowing creation of drag & drop prefabs that reference tracked player Transforms without hard references.");
            assignTrackerButtonContent = new GUIContent("Add Transform Target", "Adds the selected player tracker Transform to the VRCConstraintBase as a target");
        }

        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox(helpBoxContent);

            base.OnInspectorGUI();

            if (GUILayout.Button(assignTrackerButtonContent))
            {
                TryAlignTransformToTracker();
            }
        }

        private void TryAlignTransformToTracker()
        {
            PlayerTrackerVRCConstraint constraint = (PlayerTrackerVRCConstraint)target;

            if (constraint.Constraint == null)
            {
                Debug.LogError("[<color=#ABC>VUdon</color>][<color=#FF9600>PlayerTracker</color>] Constraint hasn't been assigned to PlayerTrackerVRCConstraint!", constraint.gameObject);

                return;
            }

            PlayerTracker playerTracker = FindObjectOfType<PlayerTracker>(true);

            if (playerTracker == null)
            {
                Debug.LogWarning("Couldn't find PlayerTracker in the scene!");

                return;
            }

            if (!playerTracker.TryGetTracker(constraint.TrackerType, out Transform trackerTransform))
            {
                Debug.LogWarning("Couldn't get the tracker Transform from PlayerTracker!");

                return;
            }

            Undo.RecordObject(constraint.Constraint, "Assign Tracker To VRCConstraint");

            constraint.Constraint.Sources.Add(new VRC.Dynamics.VRCConstraintSource(trackerTransform, constraint.Weight));
        }
    }
}
