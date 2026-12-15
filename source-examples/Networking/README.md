# Snapshot interpolation

Level 1 sends player input to the host, which runs both actors and shared puzzles. The guest discards stale actor samples, buffers timestamped poses and moves a continuous presentation clock toward a one-snapshot lag. World state uses NGO RPCs. Actor teleports or recovery reset the buffer. The excerpt depends on the host world registry, Netcode and Unity transforms. Source behavior was checked; final cross-network latency and the full current multiplayer route remain unverified.

Original source excerpts. Selected members are shown without their surrounding class, and gaps indicate omitted code. The portfolio has no Unity project configuration or redistributable scene assets. These files are for reading and have not been compiled as standalone examples.

[Source from Level1OnlinePlay.cs](Level1OnlinePlay.excerpt.cs)
