# Camera-specific night vision

Each follow camera resolves its current animal and applies visibility parameters before rendering. Ordinary animals receive a nearby clear radius and fade, while Fox can bypass the night mask. The callback clears global enable flags after rendering so another camera can bind its own values. The omitted shader family consumes these parameters. Earlier Editor captures showed separate Fox and Monkey views from different camera positions; a matched view and mobile hardware cost remain unverified.

Original source excerpts. Selected members are shown without their surrounding class, and gaps indicate omitted code. The portfolio has no Unity project configuration or redistributable scene assets. These files are for reading and have not been compiled as standalone examples.

[Source from PrototypeNightEnvironment.cs](PrototypeNightEnvironment.excerpt.cs)
