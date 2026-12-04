using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;

namespace Varneon.VUdon.PlayerTracker.Editor
{
    [CustomEditor(typeof(ConfigurablePlayerTrackerConstraint))]
    public class ConfigurablePlayerTrackerConstraintEditor : UnityEditor.Editor
    {
        private static GUIContent helpBoxContent, assignTrackerButtonContent;

        private void OnEnable()
        {
            helpBoxContent = new GUIContent("The IConstraint assigned to this Component will have the selected player tracker Transform assigned as a target on build.", EditorGUIUtility.IconContent("d_console.infoicon").image, "Useful for allowing creation of drag & drop prefabs that reference tracked player Transforms without hard references.");
            assignTrackerButtonContent = new GUIContent("Add Transform Target", "Adds the selected player tracker Transform to the IConstraint as a target");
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
            ConfigurablePlayerTrackerConstraint constraint = (ConfigurablePlayerTrackerConstraint)target;

            if (constraint.Constraint == null)
            {
                Debug.LogError("[<color=#ABC>VUdon</color>][<color=#FF9600>ConfigurablePlayerTracker</color>] Constraint hasn't been assigned to ConfigurablePlayerTrackerConstraint!", constraint.gameObject);

                return;
            }

            ConfigurablePlayerTracker playerTracker = FindObjectOfType<ConfigurablePlayerTracker>(true);

            if (playerTracker == null)
            {
                Debug.LogWarning("Couldn't find ConfigurablePlayerTracker in the scene!");

                return;
            }

            if (!playerTracker.TryGetTracker(constraint.TrackerType, out Transform trackerTransform))
            {
                Debug.LogWarning("Couldn't get the tracker Transform from ConfigurablePlayerTracker!");

                return;
            }

            Undo.RecordObject(constraint.Constraint as Component, "Assign Tracker To Constraint");

            constraint.Constraint.AddSource(new ConstraintSource() { sourceTransform = trackerTransform, weight = constraint.Weight });
        }
    }
}
