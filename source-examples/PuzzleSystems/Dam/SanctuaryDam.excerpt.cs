// Original Two Tails excerpts from SanctuaryDam.cs. See the companion README.

        internal bool CanReachDam(Vector3 position)
        {
            if (buildZone == null) return false;
            // Project onto the box's horizontal plane before checking the footprint.
            var zone = buildZone.transform;
            var zonePoint = position;
            zonePoint.y = zone.TransformPoint(buildZone.center).y;
            var offset = zone.InverseTransformPoint(zonePoint) - buildZone.center;
            var halfSize = buildZone.size * .5f;
            if (Mathf.Abs(offset.x) > halfSize.x || Mathf.Abs(offset.z) > halfSize.z) return false;
            var closest = ClosestDamPoint(position);
            return (closest - position).sqrMagnitude <= buildReach * buildReach;
        }

        private void SendWorld()
        {
            if (network == null || !network.IsServer || !network.IsListening || Time.unscaledTime < nextSnapshot) return;
            var state = interactions.State;
            bool moving = water.Level != (built ? target : initial) || Time.time <= pushUntil;
            nextSnapshot = Time.unscaledTime + (moving ? .08f : .75f);
            using var writer = new FastBufferWriter(384, Allocator.Temp);
            writer.WriteValueSafe(state);
            writer.WriteValueSafe(water.Level);
            writer.WriteValueSafe(raft.position);
            writer.WriteValueSafe(lever != null && lever.TargetOpen);
            writer.WriteValueSafe(strikeOrigin);
            foreach (var client in network.ConnectedClientsIds)
                if (client != NetworkManager.ServerClientId)
                    network.CustomMessagingManager.SendNamedMessage(WorldMessage, client, writer, NetworkDelivery.UnreliableSequenced);
        }

        private void ReadWorld(ulong sender, FastBufferReader reader)
        {
            if (sender != NetworkManager.ServerClientId) return;
            reader.ReadValueSafe(out AnimalMechanicsState state);
            reader.ReadValueSafe(out remoteWater);
            reader.ReadValueSafe(out remoteRaft);
            reader.ReadValueSafe(out bool open);
            reader.ReadValueSafe(out Vector3 strike);
            hasRemotePose = true;
            lever?.ApplyRemoteTarget(open);
            if (state.Revision <= snapshotRevision) return;
            if (state.BoardBroken && !interactions.State.BoardBroken)
                interactions.ApplySanctuaryBarricade(strike);
            snapshotRevision = state.Revision;
            interactions.Apply(state);
        }

        private void FixedUpdate()
        {
            if (water == null) return;
            float step = Time.fixedDeltaTime;
            float level = HasAuthority ? Mathf.MoveTowards(water.Level, built ? target : initial, waterRiseSpeed * step) :
                hasRemotePose ? Mathf.MoveTowards(water.Level, remoteWater, waterRiseSpeed * step * 1.4f) : water.Level;
            if (level != water.Level)
            {
                water.SetLevel(level);
                stream.position = dryStream + Vector3.up * (level - initial);
            }
            float raftHeight = level > initial ? Mathf.Max(dryRaft.y, level + raftFloatOffset) : dryRaft.y;
            var delta = Vector3.up * (raftHeight - raft.position.y);
            if (!HasAuthority)
                delta = hasRemotePose ? Vector3.MoveTowards(raft.position, remoteRaft, raftPushSpeed * step * 1.6f) - raft.position : Vector3.zero;
            else if (built && level >= target && Time.time <= pushUntil && push.sqrMagnitude > .01f)
            {
                var next = raft.position + push * (raftPushSpeed * step);
                if (water.ContainsXZ(next, .25f) && !Blocked(next - raft.position))
                    delta += next - raft.position;
            }
            else if (level <= initial) delta = dryRaft - raft.position;
            var oldDeck = deck.bounds;
            if (delta != Vector3.zero) raft.position += delta;
            SendWorld();
            for (int i = 0; i < players.Length; i++)
            {
                var player = players[i];
                if (player == null || !player.isActiveAndEnabled) continue;
                var p = player.transform.position;
                var controller = player.GetComponent<CharacterController>();
                if (delta != Vector3.zero && Mathf.Abs(controller.bounds.min.y - oldDeck.max.y) < .2f &&
                    p.x >= oldDeck.min.x && p.x <= oldDeck.max.x && p.z >= oldDeck.min.z && p.z <= oldDeck.max.z)
                    controller.Move(delta);
                if (player.GetComponent<PrototypeAnimal>().Species == PrototypeSpecies.Otter || level <= initial ||
                    !water.ContainsXZ(player.transform.position)) continue;

                if (playerModels[i] == null || !playerModels[i].gameObject.activeInHierarchy)
                    playerModels[i] = player.Facing.GetComponentInChildren<SkinnedMeshRenderer>();
                float headHeight = playerModels[i] != null ? playerModels[i].bounds.max.y : controller.bounds.max.y;
                if (headHeight <= level + .02f)
                    player.GetComponent<AnimalMechanicsActor>().Transition(respawnPoint);
            }
        }
