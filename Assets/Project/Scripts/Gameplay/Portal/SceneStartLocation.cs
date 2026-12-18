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

using Oculus.Interaction.Locomotion;
using System.Collections;
using UnityEngine;

namespace Oculus.Interaction.ComprehensiveSample
{
    /// <summary>
    /// Dictates the starting location of the player
    /// </summary>
    public class SceneStartLocation : MonoBehaviour
    {
        [SerializeField]
        private bool _setPlayerLocationOnStart = false;
        [SerializeField]
        private ReferenceActiveState _teleportHereOnRecenter = ReferenceActiveState.OptionalFalse();

        private bool _dirty;

        private IEnumerator Start()
        {
            if (OVRManager.display != null) OVRManager.display.RecenteredPose += HandleRecenter;

            if (_setPlayerLocationOnStart)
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

                SetPlayerLocation();
            }
        }

        void OnDestroy()
        {
            if (OVRManager.display != null) OVRManager.display.RecenteredPose -= HandleRecenter;
        }

        private void Update()
        {
            if (_dirty)
            {
                _dirty = false;
                SetPlayerLocation();
            }
        }

        void HandleRecenter()
        {
            if (_teleportHereOnRecenter)
            {
                _dirty = true;
            }
        }

        public void SetPlayerLocation() => LocomotePlayer(true, true);

        public void SetPlayerPosition() => LocomotePlayer(true, false);

        void LocomotePlayer(bool position = true, bool rotation = true)
        {
            PlayerLocomotor playerLocomotor = FindObjectOfType<PlayerLocomotor>();// TODO fix
            PlayerSounds.SkipNext = true;
            playerLocomotor.HandleLocomotionEvent(new LocomotionEvent(0, transform.GetPose(),
                position ? LocomotionEvent.TranslationType.Absolute : LocomotionEvent.TranslationType.None,
                rotation ? LocomotionEvent.RotationType.Absolute : LocomotionEvent.RotationType.None));
        }

        private void OnDrawGizmos()
        {
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one.SetY(0));
            Gizmos.DrawWireSphere(Vector3.zero, 0.4f); // a comfortable reach distance
            Gizmos.DrawWireSphere(Vector3.zero, 0.75f); // extreme reach
            Gizmos.DrawWireSphere(Vector3.zero, 1.70f / 2f); // stationary boundary (I think)

            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, new Vector3(0.3f, 0, 1));
            Gizmos.DrawWireSphere(new Vector3(0.35f, 0, 0), 0.12f); // where my feet are
            Gizmos.DrawWireSphere(new Vector3(-0.35f, 0, 0), 0.12f);
        }
    }
}
