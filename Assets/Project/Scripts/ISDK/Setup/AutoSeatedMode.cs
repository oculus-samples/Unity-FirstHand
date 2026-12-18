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

using System.Collections;
using UnityEngine;

namespace Oculus.Interaction.ComprehensiveSample
{
    public class AutoSeatedMode : MonoBehaviour
    {
        [SerializeField]
        private float _minimumHeight = 1.1f;

        IEnumerator Start()
        {
            while (!OVRManager.isHmdPresent)
            {
                yield return null;
            }

            Vector3 hmdPosition = Vector3.zero;
            Quaternion hmdRotation = Quaternion.identity;
            bool hasValidTracking = false;

            while (!hasValidTracking)
            {
                bool gotPose = OVRNodeStateProperties.GetNodeStatePropertyVector3(UnityEngine.XR.XRNode.Head, NodeStatePropertyType.Position, OVRPlugin.Node.Head, OVRPlugin.Step.Render, out hmdPosition);

                if (gotPose && hmdPosition != Vector3.zero)
                {
                    hasValidTracking = true;
                }
                else
                {
                    yield return null; // Wait for the next frame's handshake
                }
            }


            var rig = FindAnyObjectByType<OVRCameraRig>();
            var head = rig.centerEyeAnchor;
            var root = rig.trackingSpace;
            var height = root.InverseTransformPoint(head.position).y;

            if (height < _minimumHeight)
            {
                Debug.Log("Auto seated mode");
                SeatedMode.SetSeatedMode(true);
            }
        }
    }
}
