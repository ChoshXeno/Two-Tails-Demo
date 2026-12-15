// Original Two Tails excerpts from Level1OnlinePlay.cs. See the companion README.

        private void WorldRpc(int start, int length, double snapshotTime, Vector3[] p, Quaternion[] r, byte[] flags)
        {
            for (int i = 0; i < length; i++)
            {
                var t = sharedTransforms[start + i];
                int actor = actors[0].transform == t ? 0 : actors[1].transform == t ? 1 : -1;
                if (actor < 0)
                {
                    if (!t.localPosition.Equals(p[i]) || !t.localRotation.Equals(r[i]))
                        t.SetLocalPositionAndRotation(p[i], r[i]);
                }
                else
                {
                    double previousTime = actorSnapshotTime[actor];
                    if (snapshotTime <= previousTime) continue;
                    actorSnapshotTime[actor] = snapshotTime;
                    bool active = (flags[i] & 1) != 0;
                    int count = actorPoseCount[actor];
                    bool snap = !actorPoseReady[actor] || count == 0 ||
                        (actorPoses[actor, count - 1].Position - p[i]).sqrMagnitude > 4f;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    double arrival = Time.unscaledTimeAsDouble;
                    if (lastActorReceive[actor] > 0) actorReceiveGapMs[actor] = (arrival - lastActorReceive[actor]) * 1000;
                    lastActorReceive[actor] = arrival;
                    if (snap && actorPoseReady[actor])
                    {
                        actorSnapCount++;
                        lastActorSnapDistance = Vector3.Distance(t.localPosition, p[i]);
                    }
#endif
                    if (!active || snap)
                    {
                        count = 0;
                        actorPlaybackTime[actor] = snapshotTime - WorldInterval;
                        t.SetLocalPositionAndRotation(p[i], r[i]);
                    }
                    if (active)
                    {
                        if (count == PoseCapacity)
                        {
                            for (int j = 1; j < count; j++) actorPoses[actor, j - 1] = actorPoses[actor, j];
                            count--;
                            actorPlaybackTime[actor] = System.Math.Max(actorPlaybackTime[actor], actorPoses[actor, 0].Time);
                        }
                        actorPoses[actor, count++] = new ActorPose { Time = snapshotTime, Position = p[i], Rotation = r[i] };
                    }
                    actorPoseCount[actor] = count;
                    actorPoseReady[actor] = active;
                }
                if (t.gameObject.activeSelf != ((flags[i] & 1) != 0)) t.gameObject.SetActive((flags[i] & 1) != 0);
                if (t.TryGetComponent<Collider>(out var c) && c is not CharacterController &&
                    c.enabled != ((flags[i] & 2) != 0) && t.GetComponent<CharacterController>() == null)
                    c.enabled = (flags[i] & 2) != 0;
            }
            cargoLoop?.KeepCargoDecksLevel();
        }

        private void PresentActorPose(int actor)
        {
            int count = actorPoseCount[actor];
            if (count < 2) return;
            // Advance one continuous presentation clock. Packet arrival only
            // adds samples and never restarts the current interpolation.
            var oldest = actorPoses[actor, 0];
            var latest = actorPoses[actor, count - 1];
            double playback = actorPlaybackTime[actor];
            double error = latest.Time - playback - WorldInterval;
            float rate = Mathf.Clamp(1f + (float)(error * 2.5), .85f, 1.15f);
            playback = System.Math.Min(latest.Time, playback + Time.unscaledDeltaTime * rate);
            actorPlaybackTime[actor] = playback;
            if (playback < oldest.Time) return;
            int right = 1;
            while (right < count - 1 && actorPoses[actor, right].Time < playback) right++;
            var from = actorPoses[actor, right - 1];
            var to = actorPoses[actor, right];
            float alpha = Mathf.Clamp01((float)((playback - from.Time) / (to.Time - from.Time)));
            var position = Vector3.Lerp(from.Position, to.Position, alpha);
            var rotation = Quaternion.Slerp(from.Rotation, to.Rotation, alpha);
            var target = actors[actor].transform;
            if (!target.localPosition.Equals(position) || !target.localRotation.Equals(rotation))
                target.SetLocalPositionAndRotation(position, rotation);
        }
