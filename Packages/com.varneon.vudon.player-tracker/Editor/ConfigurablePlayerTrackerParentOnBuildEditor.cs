using UnityEditor;
using UnityEngine;

namespace Varneon.VUdon.PlayerTracker.Editor
{
    [CustomEditor(typeof(ConfigurablePlayerTrackerParentOnBuild))]
    public class ConfigurablePlayerTrackerParentOnBuildEditor : UnityEditor.Editor
    {
        private static GUIContent helpBoxContent, alignButtonContent;

        private void OnEnable()
        {
            helpBoxContent = new GUIContent("This Transform will be parented to the defined tracker on the Configurable Player Tracker.", EditorGUIUtility.IconContent("d_console.infoicon").image, "Useful for managing complex hierarchies like a HUD with multiple elements without having to navigate to the Player Tracker's hierarchy.");
            alignButtonContent = new GUIContent("Align Transform", "Aligns the Transform with the tracker on the Configurable Player Tracker.");
        }

        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox(helpBoxContent);

            base.OnInspectorGUI();

            if (GUILayout.Button(alignButtonContent))
            {
                TryAlignTransformToTracker();
            }
        }

        private void TryAlignTransformToTracker()
        {
            ConfigurablePlayerTracker playerTracker = FindObjectOfType<ConfigurablePlayerTracker>(true);

            if (playerTracker == null)
            {
                Debug.LogWarning("Couldn't find ConfigurablePlayerTracker in the scene!");

                return;
            }

            ConfigurablePlayerTrackerParentOnBuild parentOnBuild = (ConfigurablePlayerTrackerParentOnBuild)target;

            if (!playerTracker.TryGetTracker(parentOnBuild.Tracker, out Transform trackerTransform))
            {
                Debug.LogWarning("Couldn't get the tracker Transform from ConfigurablePlayerTracker!");

                return;
            }

            Transform transform = parentOnBuild.transform;

            Undo.RecordObject(transform, "Align Transform");

            transform.SetPositionAndRotation(trackerTransform.TransformPoint(parentOnBuild.LocalPosition), trackerTransform.rotation * Quaternion.Euler(parentOnBuild.LocalRotation));
        }
    }
}
