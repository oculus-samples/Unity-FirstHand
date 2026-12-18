/*
 * Copyright (c) Meta Platforms, Inc. and affiliates.
 * All rights reserved.
 *
 * Licensed under the Oculus SDK License Agreement (the "License");
 * you may not use the Oculus SDK except in compliance with the License,
 * which is provided at the time of installation or download, or which
 * otherwise accompanies this software in either electronic or hard copy form.
 *
 * You may obtain a copy of the License at
 *
 * https://developer.oculus.com/licenses/oculussdk/
 *
 * Unless required by applicable law or agreed to in writing, the Oculus SDK
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using Oculus.Interaction.Input;
using UnityEngine;
using UnityEngine.Profiling;

namespace Oculus.Interaction.ComprehensiveSample
{
    /// <summary>
    /// Updates the position of this transform to the position provided by the IHand for the specified joint.
    /// If an offsetSource is provided it will used to generate a pose to offset the joint pose by.
    ///
    /// Use the offsetSource when working with a custom hand whose bones do not align with the Oculus hand;
    /// bring the oculus hand into the prefab, align the custom hand with the oculus hand and assign the
    /// appropriate joint transform as the offset source.
    /// </summary>
    public class GloveJointTracker : MonoBehaviour
    {
        [SerializeField, Interface(typeof(IHand))]
        private MonoBehaviour _hand;
        public IHand Hand;

        [SerializeField]
        private Track _source;

        [SerializeField, Tooltip("The distance to drag behind the hand, if the distance " +
            "between this and the joint is less than this this transform wont move")]
        private float _dragDistance = 0;

        private static readonly Vector3 LEFT_LEGACY_ROTATION = new Vector3(180, 90, 0);
        private static readonly Vector3 RIGHT_LEGACY_ROTATION = new Vector3(0, -90, 0);

        public static Quaternion LegacyRotation(Quaternion rotation, Handedness hand)
        {
            return rotation * Quaternion.Euler(hand == Handedness.Left ? LEFT_LEGACY_ROTATION : RIGHT_LEGACY_ROTATION);
        }

        private Pose _offset;

        private void Awake()
        {
            Hand = _hand as IHand;
            _offset = _source.GetOffset(transform);
        }

        private void Update()
        {
            UpdatePose();
        }

        public void UpdatePose()
        {
            Profiler.BeginSample("GloveJointTracker.GetJointPose");
            HandJointId joint = HandTranslationUtils.OVRHandJointToOpenXR((int)_source.joint);
            if (!Hand.GetJointPose(joint, out var pose))
            {
                //transform.position = Vector3.down * 1000;
                Profiler.EndSample();
                return;
            }
            Profiler.EndSample();

            pose.rotation = LegacyRotation(pose.rotation, Hand.Handedness);

            if (Hand.Handedness == Handedness.Left)
            {
                pose.rotation = pose.rotation * Quaternion.Euler(0, 0, 180);
            }
            var offsetPose = _offset.GetTransformedBy(pose);

            if (_dragDistance > 0)
            {
                offsetPose.position = Vector3.MoveTowards(offsetPose.position, transform.position, _dragDistance);
            }

            transform.SetPose(offsetPose);

        }

        public void InjectHand(IHand hand)
        {
            _hand = hand as MonoBehaviour;
            Hand = hand;
        }

        [System.Serializable]
        struct Track
        {
            [SerializeField]
            public Input.Compatibility.OVR.HandJointId joint;

            [Optional]
            public Transform offsetSource;

            public Pose GetOffset(Transform forTransform)
            {
                return offsetSource ? offsetSource.Delta(forTransform) : Pose.identity;
            }
        }
    }
}
