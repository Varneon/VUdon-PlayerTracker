using JetBrains.Annotations;
using System;
using System.Linq;
using UdonSharp;
using UnityEngine;
using UnityEngine.Serialization;
using Varneon.VUdon.Editors;
using Varneon.VUdon.Logger.Abstract;
using VRC.SDK3.Dynamics.Contact.Components;
using VRC.SDKBase;

namespace Varneon.VUdon.PlayerTracker
{
    /// <summary>
    /// Configurable utility script for tracking Transforms to the local player's body, e.g. HMD, hand controllers and feet
    /// <para>Supports usage of interact tracker capsules on index fingers, knuckles and feet, providing a solution comparable to VRChat's Avatar Dynamics into worlds</para>
    /// <para>Optionally physical collider proxies can also be enabled as well, allowing players to kick objects in VR fullbody for example</para>
    /// </summary>
    [AddComponentMenu("")]
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-100000000)] // Noclip + 900000000
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class PlayerTracker : PlayerScaleUtility.Abstract.PlayerScaleCallbackReceiver
    {
        [Tooltip("Should the player's head be tracked and tracker transform to be aligned to the same orientation")]
        [FoldoutHeader("Head")]
        [FieldLabel("Track Head TrackingData")]
        [SerializeField]
        internal bool trackHead = true;

        [Tooltip("VRCPlayerApi.TrackingDataType.Head\n\nThis tracker's orientation will always match the player's HMD")]
        [FieldDisable(nameof(trackHead))]
        [FieldNullWarning]
        [SerializeField]
        internal Transform headTracker;

        [Tooltip("A child transform of head tracker which can be smoothed for comfort")]
        [FieldDisable(nameof(trackHead))]
        [FieldNullWarning]
        [SerializeField]
        internal Transform headTrackerSmoothedProxy;

        [Tooltip("Should the head tracker's proxy transform's rotation be smoothed")]
        [FieldLabel("Proxy Rotation Smoothing")]
        [FieldDisable(nameof(trackHead))]
        public bool HeadProxyRotationSmoothing;

        [Tooltip("How fast should the head rotation be smoothed\n\nNote: The default speed of 5 matches VRChat's steadycam in VR")]
        [FieldLabel("Smoothing Speed")]
        [SerializeField]
        [FieldRange(1f, 10f)]
        [FieldDisable(nameof(trackHead), nameof(HeadProxyRotationSmoothing))]
        internal float headSmoothingSpeed = 5f;

        [Tooltip("Should the head collider trigger TouchReceivers")]
        [SerializeField]
        [FieldDisable(nameof(trackHead))]
        internal bool headTriggersInteractions = true;

        [Tooltip("Should the hand controllers be tracked\n\nNote: This does not provide touch interactivity, only ability to parent objects to player's hands")]
        [FoldoutHeader("Hands (VR Only)")]
        [FieldLabel("Track Hand TrackingData")]
        [SerializeField]
        internal bool trackHands = true;

        [Tooltip("VRCPlayerApi.TrackingDataType.RightHand\n\nThis Transform will always match player's right hand")]
        [FieldDisable(nameof(trackHands))]
        [FieldNullWarning]
        [SerializeField]
        internal Transform rightHandTracker;

        [Tooltip("VRCPlayerApi.TrackingDataType.LeftHand\n\nThis Transform will always match player's left hand")]
        [FieldDisable(nameof(trackHands))]
        [FieldNullWarning]
        [SerializeField]
        internal Transform leftHandTracker;

        [Space]
        [Tooltip("Should the player's index fingers be tracked and trigger capsules to be aligned on them just like with VRChat's Avatar Dynamics\n\nThis provides touch interactivity with compatible implementations in the world utilizing TouchReceiver")]
        [FieldLabel("Track Index Finger Bones")]
        [SerializeField]
        internal bool trackIndexFingers = true;

        [Tooltip("Nearly identical right index finger to VRChat's Avatar Dynamics")]
        [FieldDisable(nameof(trackIndexFingers))]
        [FieldNullWarning]
        [SerializeField]
        internal Transform rightIndexFingerTracker;

        [Tooltip("Nearly identical left index finger to VRChat's Avatar Dynamics")]
        [FieldDisable(nameof(trackIndexFingers))]
        [FieldNullWarning]
        [SerializeField]
        internal Transform leftIndexFingerTracker;

        [Space]
        [Tooltip("Should the player's knuckles be tracked and trigger capsules to be aligned on them just like with VRChat's Avatar Dynamics\n\nThis provides touch interactivity with compatible implementations in the world utilizing TouchReceiver")]
        [FieldLabel("Track Knuckle Bones")]
        [SerializeField]
        internal bool trackKnuckles = true;

        [Tooltip("Nearly identical knuckle collider to VRChat's Avatar Dynamics")]
        [FieldDisable(nameof(trackKnuckles))]
        [FieldNullWarning]
        [SerializeField]
        internal Transform rightKnuckleTracker;

        [Tooltip("Nearly identical knuckle collider to VRChat's Avatar Dynamics")]
        [FieldDisable(nameof(trackKnuckles))]
        [FieldNullWarning]
        [SerializeField]
        internal Transform leftKnuckleTracker;

        [Space]
        [Tooltip("Should the knuckles affect physics objects in the world\n\nNote: Touch interactivity is enabled by default above, this is an extension of it allowing the physics to be manipulated")]
        [FieldLabel("Physical Knuckle Collisions")]
        [FieldDisable(nameof(trackKnuckles))]
        [SerializeField]
        [FormerlySerializedAs("physicalHands")]
        internal bool physicalKnuckles;

        [Tooltip("Physical collision proxy for pushing physics objects with right knuckle")]
        [FieldDisable(nameof(physicalKnuckles), nameof(trackKnuckles))]
        [FieldNullWarning]
        [SerializeField]
        [FormerlySerializedAs("rightKnucklePhysicsCollider")]
        internal Rigidbody rightKnuckleCollisionProxy;

        [Tooltip("Physical collision proxy for pushing physics objects with left knuckle")]
        [FieldDisable(nameof(physicalKnuckles), nameof(trackKnuckles))]
        [FieldNullWarning]
        [SerializeField]
        [FormerlySerializedAs("leftKnucklePhysicsCollider")]
        internal Rigidbody leftKnuckleCollisionProxy;

        [FoldoutHeader("Feet (VR Only)")]
        [Tooltip("Should the player's feet be tracked and trigger capsules to be aligned on them just like with VRChat's Avatar Dynamics\n\nThis provides touch interactivity with compatible implementations in the world utilizing TouchReceiver")]
        [FieldLabel("Track Foot Bones (+ Toes)")]
        [SerializeField]
        internal bool trackFeet = true;

        [Tooltip("Transform to be aligned to the player's right foot")]
        [FieldDisable(nameof(trackFeet))]
        [FieldNullWarning]
        [SerializeField]
        internal Transform rightFootTracker;

        [Tooltip("Transform to be aligned to the player's left foot")]
        [FieldDisable(nameof(trackFeet))]
        [FieldNullWarning]
        [SerializeField]
        internal Transform leftFootTracker;

        [Space]
        [Tooltip("Should the feet affect physics objects in the world\n\nNote: Touch interactivity is enabled by default above, this is an extension of it allowing the physics to be manipulated")]
        [FieldLabel("Physical Foot Collisions")]
        [FieldDisable(nameof(trackFeet))]
        [SerializeField]
        internal bool physicalFeet;

        [Tooltip("Physical collision proxy for kicking physics objects with right foot")]
        [FieldDisable(nameof(physicalFeet), nameof(trackFeet))]
        [FieldNullWarning]
        [SerializeField]
        [FormerlySerializedAs("rightFootPhysicsCollider")]
        internal Rigidbody rightFootCollisionProxy;

        [Tooltip("Physical collision proxy for kicking physics objects with left foot")]
        [FieldDisable(nameof(physicalFeet), nameof(trackFeet))]
        [FieldNullWarning]
        [SerializeField]
        [FormerlySerializedAs("leftFootPhysicsCollider")]
        internal Rigidbody leftFootCollisionProxy;

        [FoldoutHeader("Debug")]
        [Tooltip("Optional VUdon Logger for viewing avatar configuration reports in game")]
        [SerializeField]
        private UdonLogger logger;

        /// <summary>
        /// Tracker visualizers which will be visible for couple seconds every time an avatar changes and the tracker recalibrates
        /// </summary>
        [SerializeField, HideInInspector]
        private LineRenderer[] visualizers;

        private Quaternion lastHeadProxyRotation = Quaternion.identity;

        private Vector3 vector3Temp;

        /// <summary>
        /// Is the current avatar of the local player not humanoid
        /// </summary>
        private bool isNotHumanoid;

        /// <summary>
        /// Does the current avatar of the local player have a certain bone available
        /// </summary>
        private bool
            hasLeftIndex,
            hasRightIndex,
            hasLeftIndexDistal,
            hasRightIndexDistal,
            hasLeftLittleProximal,
            hasRightLittleProximal;

        [SerializeField, HideInInspector]
        private bool smoothHeadRotation;

        private VRCPlayerApi localPlayer;

        [SerializeField, HideInInspector]
        private CapsuleCollider
            leftIndexCollider,
            rightIndexCollider,
            leftKnuckleCollider,
            rightKnuckleCollider,
            leftFootCollider,
            rightFootCollider,
            leftKnucklePhysicsCollider,
            rightKnucklePhysicsCollider,
            leftFootPhysicsCollider,
            rightFootPhysicsCollider;

        [SerializeField, HideInInspector]
        private SphereCollider headCollider;

        [SerializeField, HideInInspector]
        private VRCContactSender
            headContactSender,
            leftIndexContactSender,
            rightIndexContactSender,
            leftKnuckleContactSender,
            rightKnuckleContactSender,
            leftFootContactSender,
            rightFootContactSender;

        private int
            avatarChangeCount,
            currentAvatarChangeId;

        private HumanBodyBones
            leftKnuckleBottomBone = HumanBodyBones.LeftLittleProximal,
            rightKnuckleBottomBone = HumanBodyBones.RightLittleProximal,
            leftFootFurthestBone = HumanBodyBones.LeftFoot,
            rightFootFurthestBone = HumanBodyBones.RightFoot;

        private const VRCPlayerApi.TrackingDataType
            TD_TYPE_HEAD = VRCPlayerApi.TrackingDataType.Head,
            TD_TYPE_LEFTHAND = VRCPlayerApi.TrackingDataType.LeftHand,
            TD_TYPE_RIGHTHAND = VRCPlayerApi.TrackingDataType.RightHand;

        private const HumanBodyBones
            BONE_LEFT_INDEX_INTERMEDIATE = HumanBodyBones.LeftIndexIntermediate,
            BONE_RIGHT_INDEX_INTERMEDIATE = HumanBodyBones.RightIndexIntermediate,
            BONE_LEFT_INDEX_DISTAL = HumanBodyBones.LeftIndexDistal,
            BONE_RIGHT_INDEX_DISTAL = HumanBodyBones.RightIndexDistal;

        private const string LOG_PREFIX = "[<color=#ABC>VUdon</color>][<color=#FF9600>PlayerTracker</color>] ";

        /// <summary>
        /// How long should the tracker visualizers stay visible after recalibrating
        /// </summary>
        private const float VISUALIZER_DURATION = 5f;

        private readonly Vector3 VECTOR3_ZERO = Vector3.zero;

        private readonly Quaternion QUATERNION_IDENTITY = Quaternion.identity;

        /// <summary>
        /// Reference to VRCSDK's default robot avatar mesh to be displayed in the editor as an example for where the trackers will be located on the player's body
        /// </summary>
        [NonSerialized]
        internal Mesh avatarMesh;

        private void Start()
        {
            if (!(localPlayer = Networking.LocalPlayer).IsUserInVR())
            {
                if (trackHands)
                {
                    trackHands = false;

                    Destroy(leftHandTracker.gameObject);
                    Destroy(rightHandTracker.gameObject);
                }

                if (trackIndexFingers)
                {
                    trackIndexFingers = false;

                    Destroy(leftIndexFingerTracker.gameObject);
                    Destroy(rightIndexFingerTracker.gameObject);
                }

                if (trackKnuckles)
                {
                    trackKnuckles = false;

                    Destroy(leftKnuckleTracker.gameObject);
                    Destroy(rightKnuckleTracker.gameObject);

                    if (physicalKnuckles)
                    {
                        physicalKnuckles = false;

                        Destroy(leftKnuckleCollisionProxy.gameObject);
                        Destroy(rightKnuckleCollisionProxy.gameObject);
                    }
                }

                if (trackFeet)
                {
                    trackFeet = false;

                    Destroy(leftFootTracker.gameObject);
                    Destroy(rightFootTracker.gameObject);

                    if (physicalFeet)
                    {
                        physicalFeet = false;

                        Destroy(leftFootCollisionProxy.gameObject);
                        Destroy(rightFootCollisionProxy.gameObject);
                    }
                }
            }
        }

        private void FixedUpdate()
        {
            if (physicalKnuckles)
            {
                leftKnuckleCollisionProxy.Move(leftKnuckleTracker.position, leftKnuckleTracker.rotation);
                rightKnuckleCollisionProxy.Move(rightKnuckleTracker.position, rightKnuckleTracker.rotation);
            }

            if (physicalFeet)
            {
                leftFootCollisionProxy.Move(leftFootTracker.position, leftFootTracker.rotation);
                rightFootCollisionProxy.Move(rightFootTracker.position, rightFootTracker.rotation);
            }
        }

        private void LateUpdate()
        {
            if (trackHead)
            {
                VRCPlayerApi.TrackingData td = localPlayer.GetTrackingData(TD_TYPE_HEAD);

                Quaternion rotation = td.rotation;

                headTracker.SetPositionAndRotation(td.position, rotation);

                if (smoothHeadRotation)
                {
                    lastHeadProxyRotation = Quaternion.RotateTowards(lastHeadProxyRotation, rotation, Time.deltaTime * headSmoothingSpeed * Quaternion.Angle(lastHeadProxyRotation, rotation));

                    headTrackerSmoothedProxy.rotation = lastHeadProxyRotation;
                }
            }

            if (trackHands)
            {
                VRCPlayerApi.TrackingData leftHandTD = localPlayer.GetTrackingData(TD_TYPE_LEFTHAND);
                VRCPlayerApi.TrackingData rightHandTD = localPlayer.GetTrackingData(TD_TYPE_RIGHTHAND);

                leftHandTracker.SetPositionAndRotation(leftHandTD.position, leftHandTD.rotation);
                rightHandTracker.SetPositionAndRotation(rightHandTD.position, rightHandTD.rotation);
            }
        }

        public override void PostLateUpdate()
        {
            if (isNotHumanoid) { return; }

            Vector3 leftIndexProximal = localPlayer.GetBonePosition(HumanBodyBones.LeftIndexProximal);
            Vector3 rightIndexProximal = localPlayer.GetBonePosition(HumanBodyBones.RightIndexProximal);

            if (trackIndexFingers)
            {
                Vector3 intermediate, distal;

                Quaternion curlAngle;

                if (hasRightIndex)
                {
                    if (hasRightIndexDistal)
                    {
                        intermediate = localPlayer.GetBonePosition(HumanBodyBones.RightIndexIntermediate);
                        distal = localPlayer.GetBonePosition(HumanBodyBones.RightIndexDistal);

                        curlAngle = GetCurlAngle(rightIndexProximal, intermediate, distal);

                        CalculateFingerTracker(rightIndexFingerTracker, intermediate, distal, curlAngle);
                    }
                    else
                    {
                        intermediate = localPlayer.GetBonePosition(HumanBodyBones.RightIndexProximal);
                        distal = localPlayer.GetBonePosition(HumanBodyBones.RightIndexIntermediate);

                        //curlAngle = GetCurlAngle(intermediate, distal, distal + localPlayer.GetBoneRotation(HumanBodyBones.RightIndexIntermediate) * Vector3.forward);

                        CalculateFingerTracker(rightIndexFingerTracker, intermediate, distal, QUATERNION_IDENTITY);
                    }
                }

                if (hasLeftIndex)
                {
                    if (hasLeftIndexDistal)
                    {
                        intermediate = localPlayer.GetBonePosition(HumanBodyBones.LeftIndexIntermediate);
                        distal = localPlayer.GetBonePosition(HumanBodyBones.LeftIndexDistal);

                        curlAngle = GetCurlAngle(leftIndexProximal, intermediate, distal);

                        CalculateFingerTracker(leftIndexFingerTracker, intermediate, distal, curlAngle);
                    }
                    else
                    {
                        intermediate = localPlayer.GetBonePosition(HumanBodyBones.LeftIndexProximal);
                        distal = localPlayer.GetBonePosition(HumanBodyBones.LeftIndexIntermediate);

                        //curlAngle = GetCurlAngle(intermediate, distal, distal + localPlayer.GetBoneRotation(HumanBodyBones.LeftIndexIntermediate) * Vector3.forward);

                        CalculateFingerTracker(leftIndexFingerTracker, intermediate, distal, QUATERNION_IDENTITY);
                    }
                }
            }

            if (trackKnuckles)
            {
                leftKnuckleTracker.SetPositionAndRotation(leftIndexProximal, Quaternion.LookRotation(leftIndexProximal - localPlayer.GetBonePosition(leftKnuckleBottomBone)));

                rightKnuckleTracker.SetPositionAndRotation(rightIndexProximal, Quaternion.LookRotation(rightIndexProximal - localPlayer.GetBonePosition(rightKnuckleBottomBone)));
            }

            if (trackFeet)
            {
                Vector3 leftFootFurthestPoint = localPlayer.GetBonePosition(leftFootFurthestBone);
                Vector3 rightFootFurthestPoint = localPlayer.GetBonePosition(rightFootFurthestBone);

                leftFootTracker.SetPositionAndRotation(leftFootFurthestPoint, Quaternion.LookRotation(leftFootFurthestPoint - localPlayer.GetBonePosition(HumanBodyBones.LeftFoot)));
                rightFootTracker.SetPositionAndRotation(rightFootFurthestPoint, Quaternion.LookRotation(rightFootFurthestPoint - localPlayer.GetBonePosition(HumanBodyBones.RightFoot)));
            }
        }

        private static Quaternion GetCurlAngle(Vector3 proximal, Vector3 intermediate, Vector3 distal)
        {
            return Quaternion.FromToRotation(proximal - intermediate, intermediate - distal);
        }

        private static Vector3 ExtrapolateDistal(Vector3 intermediate, Vector3 distal, Quaternion curlAngle)
        {
            return distal + curlAngle * (distal - intermediate);
        }

        public void CheckAvailableBones()
        {
            isNotHumanoid = localPlayer.GetBonePosition(HumanBodyBones.Hips).Equals(VECTOR3_ZERO);

            // Player is not humanoid and bones can't be tracked
            if (isNotHumanoid)
            {
                LogWarning("Avatar is not humanoid! Disabling humanoid tracking...");

                return;
            }

            hasLeftIndex = !localPlayer.GetBonePosition(BONE_LEFT_INDEX_INTERMEDIATE).Equals(VECTOR3_ZERO);
            hasRightIndex = !localPlayer.GetBonePosition(BONE_RIGHT_INDEX_INTERMEDIATE).Equals(VECTOR3_ZERO);

            hasLeftIndexDistal = !localPlayer.GetBonePosition(BONE_LEFT_INDEX_DISTAL).Equals(VECTOR3_ZERO);
            hasRightIndexDistal = !localPlayer.GetBonePosition(BONE_RIGHT_INDEX_DISTAL).Equals(VECTOR3_ZERO);

            hasLeftLittleProximal = !localPlayer.GetBonePosition(HumanBodyBones.LeftLittleProximal).Equals(VECTOR3_ZERO);
            hasRightLittleProximal = !localPlayer.GetBonePosition(HumanBodyBones.RightLittleProximal).Equals(VECTOR3_ZERO);

            leftKnuckleBottomBone = hasLeftLittleProximal ? HumanBodyBones.LeftLittleProximal : HumanBodyBones.LeftRingProximal;
            rightKnuckleBottomBone = hasRightLittleProximal ? HumanBodyBones.RightLittleProximal : HumanBodyBones.RightRingProximal;

            bool hasLeftToes = !localPlayer.GetBonePosition(HumanBodyBones.LeftToes).Equals(VECTOR3_ZERO);
            bool hasRightToes = !localPlayer.GetBonePosition(HumanBodyBones.RightToes).Equals(VECTOR3_ZERO);

            leftFootFurthestBone = hasLeftToes ? HumanBodyBones.LeftToes : HumanBodyBones.LeftFoot;
            rightFootFurthestBone = hasRightToes ? HumanBodyBones.RightToes : HumanBodyBones.RightFoot;

            Log($"Tracker calibration complete!\n\tHasIndexDistals: {ToLogString(hasLeftIndexDistal && hasRightIndexDistal)}\n\tHasLittleProximal: {ToLogString(hasLeftLittleProximal && hasRightLittleProximal)}\n\tHasToes: {ToLogString(hasLeftToes && hasRightToes)}");
        }

        public override void OnPlayerScaleChanged(float newPlayerScale)
        {
            CheckAvailableBones();

            // Player is not humanoid and bones can't be tracked
            if (isNotHumanoid) { return; }

            float fingerRadius = newPlayerScale * 0.01f;

            float rightDistance, leftDistance;

            if (trackIndexFingers)
            {
                rightDistance = Vector3.Distance(localPlayer.GetBonePosition(HumanBodyBones.RightIndexIntermediate), localPlayer.GetBonePosition(hasRightIndexDistal ? HumanBodyBones.RightIndexDistal : HumanBodyBones.RightIndexProximal));
                leftDistance = Vector3.Distance(localPlayer.GetBonePosition(HumanBodyBones.LeftIndexIntermediate), localPlayer.GetBonePosition(hasLeftIndexDistal ? HumanBodyBones.LeftIndexDistal : HumanBodyBones.LeftIndexProximal));

                Log("Apply Index Finger Collider Properties");

                ApplyColliderProperties(leftIndexCollider, fingerRadius, leftDistance * 2f, leftIndexContactSender, visualizers[1]);
                ApplyColliderProperties(rightIndexCollider, fingerRadius, rightDistance * 2f, rightIndexContactSender, visualizers[2]);
            }

            if (trackKnuckles)
            {
                rightDistance = Vector3.Distance(localPlayer.GetBonePosition(HumanBodyBones.RightIndexProximal), localPlayer.GetBonePosition(rightKnuckleBottomBone));
                leftDistance = Vector3.Distance(localPlayer.GetBonePosition(HumanBodyBones.LeftIndexProximal), localPlayer.GetBonePosition(leftKnuckleBottomBone));

                Log("Apply Knuckle Collider Properties");

                ApplyColliderProperties(leftKnuckleCollider, fingerRadius * 2f, leftDistance, leftKnuckleContactSender, visualizers[3]);
                ApplyColliderProperties(rightKnuckleCollider, fingerRadius * 2f, rightDistance, rightKnuckleContactSender, visualizers[4]);

                if (physicalKnuckles)
                {
                    ApplyColliderProperties(leftKnucklePhysicsCollider, fingerRadius * 2f, leftDistance);
                    ApplyColliderProperties(rightKnucklePhysicsCollider, fingerRadius * 2f, rightDistance);
                }
            }

            if (trackFeet)
            {
                rightDistance = Vector3.Distance(localPlayer.GetBonePosition(HumanBodyBones.RightFoot), localPlayer.GetBonePosition(rightFootFurthestBone));
                leftDistance = Vector3.Distance(localPlayer.GetBonePosition(HumanBodyBones.LeftFoot), localPlayer.GetBonePosition(leftFootFurthestBone));

                float footRadius = newPlayerScale * 0.05f;

                Log("Apply Foot Collider Properties");

                ApplyColliderProperties(leftFootCollider, footRadius, leftDistance, leftFootContactSender, visualizers[5]);
                ApplyColliderProperties(rightFootCollider, footRadius, rightDistance, rightFootContactSender, visualizers[6]);

                if (physicalFeet)
                {
                    ApplyColliderProperties(leftFootPhysicsCollider, footRadius, leftDistance);
                    ApplyColliderProperties(rightFootPhysicsCollider, footRadius, rightDistance);
                }
            }

            if (trackHead && headCollider)
            {
                float radius = newPlayerScale * 0.1f;
                Vector3 center = new Vector3(0f, -0.02f, -0.08f) * newPlayerScale;

                headCollider.radius = radius;
                headCollider.center = center;

                headContactSender.radius = radius;
                headContactSender.position = center;

                visualizers[0].widthMultiplier = radius * 2f;
            }

            EnableVisualizers();
        }

        private static void ApplyColliderProperties(CapsuleCollider collider, float radius, float distance, VRCContactSender contactSender = null, LineRenderer visualizer = null)
        {
            float diameter = radius * 2f;

            Vector3 distanceZVector = new Vector3(0f, 0f, -distance);

            if(visualizer)
            {
                visualizer.widthMultiplier = diameter;

                visualizer.SetPosition(1, distanceZVector);
            }

            float height = distance + diameter;
            Vector3 center = distanceZVector / 2f;

            collider.radius = radius;
            collider.height = distance + diameter;
            collider.center = center;

            if (contactSender)
            {
                contactSender.radius = radius;
                contactSender.height = height;
                contactSender.position = center;
            }
        }

        private static void CalculateFingerTracker(Transform tracker, Vector3 intermediate, Vector3 distal, Quaternion curlAngle)
        {
            Vector3 extrapolatedDistal = ExtrapolateDistal(intermediate, distal, curlAngle);

            tracker.SetPositionAndRotation(extrapolatedDistal, Quaternion.LookRotation(extrapolatedDistal - intermediate));
        }

        private void EnableVisualizers()
        {
            avatarChangeCount++;

            SetVisualizersActive(true);

            SendCustomEventDelayedSeconds(nameof(TryDisableVisualizers), VISUALIZER_DURATION);
        }

        public void TryDisableVisualizers()
        {
            if(++currentAvatarChangeId < avatarChangeCount) { return; }

            SetVisualizersActive(false);
        }

        private void SetVisualizersActive(bool active)
        {
            foreach(LineRenderer visualizer in visualizers)
            {
                if (visualizer) { visualizer.enabled = active; }
            }
        }

        [PublicAPI]
        public bool TryGetTracker(TrackerTransformType type, out Transform tracker)
        {
            switch (type)
            {
                case TrackerTransformType.HeadRaw: tracker = headTracker; break;
                case TrackerTransformType.HeadSmooth: tracker = headTrackerSmoothedProxy; break;
                case TrackerTransformType.HandLeft: tracker = leftHandTracker; break;
                case TrackerTransformType.HandRight: tracker = rightHandTracker; break;
                case TrackerTransformType.IndexFingerLeft: tracker = leftIndexFingerTracker; break;
                case TrackerTransformType.IndexFingerRight: tracker = rightIndexFingerTracker; break;
                case TrackerTransformType.FootLeft: tracker = leftFootTracker; break;
                case TrackerTransformType.FootRight: tracker = rightFootTracker; break;
                default:
                    Debug.LogWarningFormat("{0}TrackingTransformType '<color=#FEDCBA>{1}</color>' is not compatible with PlayerTracker!", LOG_PREFIX, type);
                    tracker = null;
                    break;
            }

            return tracker != null;
        }

        private void Log(string message)
        {
            if (logger)
            {
                logger.Log(string.Concat(LOG_PREFIX, message));
            }
        }

        private void LogWarning(string message)
        {
            if (logger)
            {
                logger.LogWarning(string.Concat(LOG_PREFIX, message));
            }
        }

        private static string ToLogString(bool value) => value ? "<color=#00FF00>True</color>" : "<color=#FF0000>False</color>";

#if UNITY_EDITOR && !COMPILER_UDONSHARP
        private void OnDrawGizmosSelected()
        {
            if(avatarMesh)
            {
                Color originalColor = Gizmos.color;

                Gizmos.color = new Color(0.25f, 0.5f, 0.75f, 0.25f);

                Gizmos.DrawMesh(avatarMesh, 0, transform.position, transform.rotation);
                Gizmos.DrawMesh(avatarMesh, 1, transform.position, transform.rotation);

                Gizmos.color = originalColor;
            }
        }

        private void InitializeOnBuild()
        {
            visualizers = GetComponentsInChildren<InteractTracker>(true).Select(t => t.Visualizer).ToArray();

            if (trackHead = trackHead && headTracker)
            {
                smoothHeadRotation = HeadProxyRotationSmoothing && headTrackerSmoothedProxy != null;

                headCollider = headTracker.GetComponent<SphereCollider>();
                headContactSender = headTracker.GetComponent<VRCContactSender>();

                if (!headTriggersInteractions)
                {
                    DestroyImmediate(headTracker.GetComponent<InteractTracker>());
                    DestroyImmediate(headTracker.GetComponent<Collider>());
                    DestroyImmediate(headTracker.GetComponent<Rigidbody>());
                    DestroyImmediate(headTracker.GetComponent<LineRenderer>());
                    DestroyImmediate(headTracker.GetComponent<VRCContactSender>());
                }
            }
            else
            {
                DestroyImmediate(headTracker.gameObject);
            }

            if(!(trackHands = trackHands && leftHandTracker && rightHandTracker))
            {
                DestroyImmediate(leftHandTracker.gameObject);
                DestroyImmediate(rightHandTracker.gameObject);
            }

            if (trackIndexFingers = trackIndexFingers && leftIndexFingerTracker && rightIndexFingerTracker)
            {
                leftIndexCollider = leftIndexFingerTracker.GetComponent<CapsuleCollider>();
                rightIndexCollider = rightIndexFingerTracker.GetComponent<CapsuleCollider>();
                leftIndexContactSender = leftIndexFingerTracker.GetComponent<VRCContactSender>();
                rightIndexContactSender = rightIndexFingerTracker.GetComponent<VRCContactSender>();
            }
            else
            {
                DestroyImmediate(leftIndexFingerTracker.gameObject);
                DestroyImmediate(rightIndexFingerTracker.gameObject);
            }

            if (trackKnuckles = trackKnuckles && leftKnuckleTracker && rightKnuckleTracker)
            {
                leftKnuckleCollider = leftKnuckleTracker.GetComponent<CapsuleCollider>();
                rightKnuckleCollider = rightKnuckleTracker.GetComponent<CapsuleCollider>();
                leftKnuckleContactSender = leftKnuckleTracker.GetComponent<VRCContactSender>();
                rightKnuckleContactSender = leftKnuckleTracker.GetComponent<VRCContactSender>();
            }
            else
            {
                DestroyImmediate(leftKnuckleTracker.gameObject);
                DestroyImmediate(rightKnuckleTracker.gameObject);
            }

            if (physicalKnuckles = physicalKnuckles && trackKnuckles && leftKnuckleCollisionProxy && rightKnuckleCollisionProxy)
            {
                leftKnucklePhysicsCollider = leftKnuckleCollisionProxy.GetComponent<CapsuleCollider>();
                rightKnucklePhysicsCollider = rightKnuckleCollisionProxy.GetComponent<CapsuleCollider>();
            }
            else
            {
                DestroyImmediate(leftKnuckleCollisionProxy.gameObject);
                DestroyImmediate(rightKnuckleCollisionProxy.gameObject);
            }

            if (trackFeet = trackFeet && leftFootTracker && rightFootTracker)
            {
                leftFootCollider = leftFootTracker.GetComponent<CapsuleCollider>();
                rightFootCollider = rightFootTracker.GetComponent<CapsuleCollider>();
                leftFootContactSender = leftFootTracker.GetComponent<VRCContactSender>();
                rightFootContactSender = rightFootTracker.GetComponent<VRCContactSender>();
            }
            else
            {
                DestroyImmediate(leftFootTracker.gameObject);
                DestroyImmediate(rightFootTracker.gameObject);
            }

            if (physicalFeet = physicalFeet && trackFeet && leftFootCollisionProxy && rightFootCollisionProxy)
            {
                leftFootPhysicsCollider = leftFootCollisionProxy.GetComponent<CapsuleCollider>();
                rightFootPhysicsCollider = rightFootCollisionProxy.GetComponent<CapsuleCollider>();
            }
            else
            {
                DestroyImmediate(leftFootCollisionProxy.gameObject);
                DestroyImmediate(rightFootCollisionProxy.gameObject);
            }
        }

        [UsedImplicitly]
        [UnityEditor.Callbacks.PostProcessScene(-1)]
        private static void InitializeTrackersOnBuild()
        {
            foreach (PlayerTracker tracker in FindObjectsByType<PlayerTracker>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                tracker.InitializeOnBuild();
            }
        }
#endif
    }
}
