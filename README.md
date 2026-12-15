<div align="center">

<img src="media/branding/hero-banner.png" alt="Illustrated Two Tails banner with the six animals beside a woodland river" width="100%">

# Two Tails

**Two animals. Different abilities. One shared journey.**

A 3D cooperative puzzle adventure about two animals searching for their friends after a flood. Play side by side on one screen or join a private online room.

![Unity 6000.6.8f1](https://img.shields.io/badge/Unity-6000.6.8f1-252525)
![C sharp](https://img.shields.io/badge/Language-C%23-512BD4)
![Universal Render Pipeline](https://img.shields.io/badge/Rendering-URP-266A58)
![Netcode for GameObjects](https://img.shields.io/badge/Multiplayer-Netcode%20for%20GameObjects-17436B)

[Watch Gameplay Demo](#gameplay-demo) · [Download Windows Alpha](#download--play) · [Explore Technical Architecture](#technical-architecture) · [View Engineering Documentation](source-examples/README.md)

</div>

This portfolio presents the game's architecture and selected source examples. The complete Unity project is maintained separately. The examples do not provide a playable Unity checkout. Playable builds are distributed separately through GitHub Releases.

## Download & Play

**[Download Alpha 1.1 for Windows x64](https://github.com/ChoshXeno/Two-Tails-Demo/releases/download/v1.1.0-alpha/TwoTailsAlpha1.1.zip)** (306 MiB). See the [release notes](https://github.com/ChoshXeno/Two-Tails-Demo/releases/tag/v1.1.0-alpha) and [player guide](docs/PLAYER_GUIDE.md) for extraction, controls, and multiplayer setup.
The Alpha 1.1 ZIP passed an integrity check and a Windows startup smoke test. Full progression, independent online co-op and Android device testing remain unverified.

*Android download pending build and device validation.*

<!-- ANDROID_DOWNLOAD_URL: Link the approved APK if available. -->

## Gameplay Demo

<p align="center">
  <a href="https://youtu.be/tZt4ZbduH2c"><img src="https://i.ytimg.com/vi/tZt4ZbduH2c/maxresdefault.jpg" alt="Watch the official Two Tails gameplay demo on YouTube" width="800"></a>
</p>

<p align="center"><a href="https://youtu.be/tZt4ZbduH2c">Watch the gameplay demo on YouTube</a></p>

## About the Game

When a flood separates a group of animal friends, two unlikely heroes set out to find them. Together, they cross broken paths, navigate dark forests and flooded terrain, and help stranded wildlife find safety.

Two Tails is a 3D cooperative puzzle adventure built around **communication, companionship and complementary abilities**. Rather than asking two players to perform identical tasks, it gives each animal a different way to perceive and interact with the world. Progress depends on understanding what a partner can do, sharing information and finding solutions together.

Developed as a Final Year Project for the **Bachelor of Computer Science (Interactive Software Development)** at **Tunku Abdul Rahman University of Management and Technology (TAR UMT)**, the game is designed for friends, couples and families who want a shared adventure. Its cozy storybook-inspired identity and environmental themes encourage curiosity, empathy and teamwork.

The adventure is intentionally non-combat: obstacles are overcome through exploration, environmental interaction and teamwork rather than fighting enemies. Its educational goal is to encourage curiosity about animal adaptations and environmental conservation without interrupting the adventure with lengthy lessons.

The current alpha focuses on Night Forest and the Animal Sanctuary, forming the foundation for a larger wildlife rescue adventure.

## Core Features

- **Asymmetric cooperative gameplay.** Two players use complementary animal abilities, share information and take different routes to solve a common problem. Neither role is intended to be merely a follower.
- **Animal-specific perspectives.** Fox sees farther in darkness while Monkey relies on nearby visibility and environmental light. Fox Signal lets Fox highlight registered objects for their partner, supporting communication beyond verbal directions.
- **Six playable animals.** Fox, Monkey, Beaver, Otter, Elephant and Rabbit each offer a distinct way to interact with the environment. Fox and Monkey lead the current story chapter; all six are playable in the Sanctuary.
- **Environmental and physics-based puzzles.** Coordinate weighted crates, seesaws, pressure plates, moving platforms, climbing routes and changing water levels. The environment itself becomes part of the puzzle.
- **Wildlife rescue and story-driven progression.** Explore the aftermath of a flood, encounter stranded animals and reunite at shared checkpoints. Level 1 includes an Otter rescue and a two-player finish leading to the Sanctuary. Rescuing the remaining friends across later chapters (In progress).
- **Animal Sanctuary.** A shared refuge where players can exchange animals and explore ability-dependent interactions involving a dam, raft, drawbridge and mine entrance. Expanded collectible displays and hub activities (In progress).
- **Local and online co-op.** Play side by side using split-screen cameras or create a private online room with an invitation code. Final cross-network acceptance remains pending.
- **Mobile-oriented controls.** Landscape touch controls, contextual actions and safe-area handling complement keyboard input. Validated Android distribution and physical-device acceptance (In progress).
- **A multi-chapter adventure.** Night Forest introduces Fox and Monkey's complementary roles. Riverside, designed around Beaver and Otter, and Human Habitat, designed around Elephant and Rabbit (In progress).
- **Non-combat adventure.** Solve environmental challenges through observation, movement and animal abilities rather than fighting enemies.
- **Animal Knowledge Journal (In progress).** Discover short wildlife facts through animal encounters, ability use and exploration.
- **Environmental collectibles (In progress).** Discover objects associated with human impacts on habitats, such as discarded plastic and fishing equipment, to encourage environmental awareness.
- **Environmental awareness through play.** Flooded landscapes, wildlife rescue and changing habitats connect the story to environmental challenges. Broader environmental storytelling across later chapters (In progress).

> **Status note:** (In progress) identifies planned or unfinished scope, not features guaranteed to be available in the current alpha or under active development today.

## Meet the Animals

Every animal contributes a different strength to the team. Abilities draw on recognizable animal characteristics, with stylized gameplay adaptations rather than strict biological simulation. This makes each character both a cooperative puzzle-solving role and an opportunity to learn about wildlife.

*Character concept and multiview reference artwork.*

| Fox | Monkey |
| --- | --- |
| <img src="media/characters/fox.png" alt="Fox character concept sheet with front, side and back views" width="360"><br>The team's guide, able to reveal paths and landmarks that others cannot easily see.<br><br>**Abilities** — Night vision and Fox Signal in Level 1; shares spatial information with a partner. Inspired by the fox’s sensory adaptations.<br><br>**Where to play** — Level 1: Night Forest; Sanctuary | <img src="media/characters/monkey.png" alt="Monkey character concept sheet with front, side and back views" width="360"><br>An agile explorer who reaches elevated routes and operates mechanisms from otherwise inaccessible places.<br><br>**Abilities** — Vine-wall climbing, rope climbing and swinging on authored traversal routes.<br><br>**Where to play** — Level 1: Night Forest; Sanctuary |

| Beaver | Otter |
| --- | --- |
| A resourceful builder who reshapes the environment to help the team move forward.<br><br>**Abilities** — Collects wood, builds and reclaims dam pieces, changes water levels and affects the raft.<br><br>**Where to play** — Sanctuary; Level 2: Riverside (In progress) | <img src="media/characters/otter.png" alt="Otter character concept sheet with front, side and back views" width="360"><br>A water-loving explorer who brings mobility to flooded environments.<br><br>**Abilities** — Swimming, diving and surfacing in configured water; inspired by aquatic adaptations.<br><br>**Where to play** — Sanctuary; appears as a rescue character in Level 1; Level 2: Riverside (In progress) |

| Elephant | Rabbit |
| --- | --- |
| <img src="media/characters/elephant.png" alt="Elephant character concept sheet with front, side and back views" width="360"><br>A powerful teammate who can overcome obstacles that smaller animals cannot move.<br><br>**Abilities** — Heavy interactions and contextual Strike, including the mine barricade. Earlier heavy-block gap courses are prototypes.<br><br>**Where to play** — Sanctuary; Level 3: Human Habitat (In progress) | <img src="media/characters/rabbit.png" alt="Rabbit character concept sheet with front, side and back views" width="360"><br>A small, nimble explorer who can reach places larger animals cannot enter.<br><br>**Abilities** — Double jump (a stylized interpretation of agility) and a smaller collision profile for low passages, including the mine entrance opening.<br><br>**Where to play** — Sanctuary; Level 3: Human Habitat (In progress) |

The intended chapter pairings explore three forms of cooperation: **information and traversal** (Fox and Monkey), **environmental construction and aquatic movement** (Beaver and Otter), and **strength and agility** (Elephant and Rabbit). The latter two pairings are part of the broader design vision; their abilities are currently available in the Sanctuary, not complete story chapters.

*Beaver’s concept illustration is pending.*
<!-- BEAVER_CHARACTER_RENDER: docs/images/characters/beaver.png -->

## Gameplay Showcase

<p align="center"><img src="media/gameplay/gameplay.gif" alt="Stacked split-screen gameplay showing Fox and Monkey in Night Forest" width="640"></p>

*Two local player views show the same Night Forest area from different perspectives.*

### Asymmetric Gameplay & Night Vision

| Fox’s Perspective | Monkey’s Perspective |
| --- | --- |
| <img src="media/gameplay/fox-view.gif" alt="Fox’s gameplay view shows rocks, trees and paths farther into the Night Forest" width="420"> | <img src="media/gameplay/monkey-view.gif" alt="Monkey’s gameplay view shows nearby ground and lantern-lit areas against darker surroundings" width="420"> |
| Fox can see more of the route and call out landmarks. | Monkey relies on nearby visibility and lanterns, and can reach climbing routes Fox cannot. |

The camera-specific visibility system gives each player different information. Sharing landmarks and coordinating routes lets Fox’s wider view complement Monkey’s traversal. This makes communication part of the [human-centred design](#game-design--human-centred-design). [Visibility implementation](source-examples/Rendering/Animal-Visibility/README.md)

<!-- COOP_PUZZLE_SCREENSHOT: docs/images/gameplay/cooperative-seesaw.jpg -->
<!-- MULTIPLAYER_SCREENSHOT: docs/images/gameplay/online-coop.jpg -->
<!-- FOX_SIGNAL_GIF: docs/gifs/fox-signal.gif -->
<!-- MONKEY_TRAVERSAL_GIF: docs/gifs/monkey-traversal.gif -->
<!-- ANIMAL_ABILITY_SCREENSHOT: docs/images/gameplay/dam-and-water.jpg -->

## World & Environment

### Night Forest

| From the trail | Looking over the river |
| --- | --- |
| <img src="media/environments/night-forest-1.png" alt="Fox and Monkey overlook a dark woodland route dotted with lanterns" width="420"> | <img src="media/environments/night-forest-2.png" alt="Night Forest river winding between forest, rocks and lit paths" width="420"> |

*Night Forest gameplay screenshots. Pools of light mark parts of the route through the wooded river valley.*

### Sanctuary Hub

<p align="center"><img src="media/environments/sanctuary.png" alt="In-game view of the Animal Sanctuary showing the sheltered refuge and animals" width="850"></p>

*The Sanctuary is a refuge where players regroup, exchange animals and experiment with their abilities.*

## Game Design & Human-Centred Design

**Design question:** How can a non-combat cooperative adventure help people with different gaming experience communicate, solve problems together and learn about wildlife through play?

Two Tails was designed for friends, couples, parent-child pairs and casual puzzle players, with teenagers and young adults as the primary audience. The design treats cooperation as a social experience rather than simply a multiplayer feature. The academic requirements analysis combines literature review, analysis of existing games and a questionnaire of potential players.

### User research & design decisions

The Project I questionnaire collected **16 responses**. Mobile was the most commonly used gaming platform, and respondents included both daily players and people who rarely or never play games.

| Research finding | Design response |
| --- | --- |
| 9 of 11 respondents enjoyed cooperative games; 10 of 11 enjoyed online multiplayer. | Make two-player cooperation central, with local split screen and private online sessions. |
| 7 of 16 definitely wanted communication-based puzzles; 9 of 16 answered maybe. | Create complementary roles and manageable communication challenges, supported by Fox Signal. |
| 14 of 16 preferred the idea of playing as animals. | Give six animals recognizable, distinct abilities that affect puzzle solutions rather than cosmetic differences alone. |
| 15 of 16 wanted an animal-based game that teaches wildlife and nature. | Integrate animal adaptations and environmental storytelling; extend learning through a Knowledge Journal and collectibles (In progress). |
| 11 of 16 rated enjoyment of learning through games 4 or 5 out of 5. | Keep educational content brief, contextual and secondary to enjoyable gameplay. |
| 6 of 16 played daily; 5 rarely or never played. | Use simple controls, contextual actions, forgiving recovery and progressively introduced mechanics. |

*Source: Two Tails Project I academic report, Chapter 3, sections 3.2.3–3.4, printed pp. 43–58. The exploratory sample is small and predominantly young and male; these findings informed requirements, but do not establish population-wide preferences or validate the final game's usability.*

### From player needs to gameplay and engineering

| Design principle | Gameplay response | Technical implementation |
| --- | --- | --- |
| Meaningful interdependence | Fox identifies a route while Monkey reaches inaccessible areas. | Animal-specific ability controllers, traversal and camera-specific visibility. |
| Clear communication | Fox Signal provides a shared visual reference across different perspectives. | Spatial filtering, outline rendering, synchronized selection and timed fade-out. |
| Shared accomplishment | Both players coordinate weighted puzzles, mechanisms and rescue progression. | Physics interactions, authoritative multiplayer state and shared completion conditions. |
| Accessible learning and recovery | Contextual actions, checkpoints and individual fall recovery. | Input abstraction, contextual HUD and respawn logic. |
| Flexible social play | Side-by-side or private online cooperation. | Split-screen cameras, Netcode for GameObjects and Relay sessions. |
| Learning through exploration | Animal abilities, flood-rescue narrative and changing habitats. | Ability-dependent interactions and dynamic water; expanded educational journal and collectibles (In progress). |

### Puzzle design & environmental learning

The intended puzzle variety combines logic, exploration, physics, platforming and timing rather than disconnected mini-games. Each challenge is grounded in what the animals can do. Night Forest explores information and traversal; Riverside is intended to explore construction and aquatic movement; Human Habitat is intended to explore strength and agility (later chapters In progress).

The flood-rescue narrative gives these challenges a shared purpose. Players experience environmental conditions through darkness, damaged routes and changing water levels, while the Sanctuary offers a safe place to regroup and experiment. The planned educational journal and environmental collectibles extend this experience with short facts about wildlife and human impacts on habitats, without turning the game into a conventional educational application.

### Iterative development & evaluation

The academic project adopted Rapid Application Development (RAD): requirements planning, user design, rapid construction and implementation. Development translated research-informed requirements into hand-drawn layouts, graybox prototypes, animal ability tests, environment authoring and targeted Play Mode checks. Iterations refined jump distances, visibility, rope spacing, seesaw balance, pressure-plate behavior and contextual rescue hints.

The questionnaire establishes early player preferences, while the engineering checks below establish scoped implementation evidence. Neither substitutes for a formal usability evaluation of the final build. Representative player-pair testing, mixed-experience accessibility evaluation and physical mobile-device acceptance remain future validation priorities.

## Technical Architecture

The diagram describes the complete game. The linked examples cover selected parts of the implementation.

```mermaid
flowchart TD
    Menu["MainMenu: adventure flow and lobby"]
    Room["Unity Auth, Sessions and Relay"]
    Route["Storybook and scene routing"]
    Local["Level 1 split screen: two local input maps"]
    Online["Level 1 online: owned input to NGO host"]
    Motor["Shared motor and animal abilities"]
    World["Level 1 traversal, physics and story"]
    Snapshot["World state and buffered guest poses"]
    View["Follow cameras, contextual HUD and Animator"]
    Vision["Camera-specific URP vision and Fox Signal outlines"]
    Hub["Shared Sanctuary: animal exchange, dam and entrances"]

    Menu --> Route
    Menu --> Room --> Online
    Route --> Local
    Route --> Online
    Local --> Motor
    Online --> Motor
    Motor --> World
    Motor --> View
    World --> Snapshot --> View
    World --> Vision
    View --> Vision
    River["Spline-authored river mesh"] --> Vision
    River --> World
    World -->|Both players ready| Hub
    Hub -->|Level 1 entrance| Route
```

- **Session and routing.** Anonymous authentication precedes private session creation or code joining. Relay carries the Netcode for GameObjects connection. The adventure flow handles Ready state, storybook playback and scene changes, with the host driving online scene transitions.
- **Simulation and presentation.** Level 1 Online sends seat input to the host, which runs both actors and shared puzzle simulation. Clients receive world state and present buffered actor poses. Sanctuary uses owner-driven avatar movement with host-authorized shared interactions and progression. [Level 1 online](source-examples/Networking/README.md) · [Sanctuary](#meet-the-animals)
- **Camera, input and assets.** Each local seat has its own follow camera and input map. The contextual HUD drives the shared movement and ability paths. Species presentation selects a visual prefab and drives its Animator from gameplay state.
- **Authoring.** The Blockout Toolkit validates authored markers and exports level blueprints for handoff. The spline river tool generates mesh geometry and UVs for the stylized URP water shader. [Spline river walkthrough](docs/architecture/SPLINE_RIVER.md)

<details>
<summary>Rendering and mobile considerations</summary>

Separate PC and mobile URP settings use different render scales and texture requirements. Sanctuary uses a reduced terrain detail distance on mobile and filters standby outlines by camera. The game has landscape touch controls with safe-area handling. Device performance, layout and sustained play remain awaiting testing on a physical device.

</details>

## Engineering Highlights

The technical systems below support the intended player experience: responsive cooperation, readable individual perspectives, reliable shared puzzle state and environments that can be authored around complementary abilities. The linked source examples and walkthroughs document the actual implementation and its verification limits.

[Networking and snapshot interpolation](source-examples/Networking/README.md) · [Spline River](docs/architecture/SPLINE_RIVER.md) · [Fox Signal](source-examples/AnimalAbilities/Fox-Signal/README.md) · [Animal movement](source-examples/AnimalAbilities/Movement/README.md) · [Character-specific visibility](source-examples/Rendering/Animal-Visibility/README.md) · [Seesaw](source-examples/PuzzleSystems/Seesaw/README.md) · [Beaver dam](source-examples/PuzzleSystems/Dam/README.md)

*River tooling captures and a standalone technical diagram are pending.*

<!-- SPLINE_RIVER_EDITOR_SCREENSHOT: docs/images/gameplay/spline-river-editor.jpg -->

<!-- SPLINE_RIVER_GAMEPLAY_SCREENSHOT: docs/images/gameplay/spline-river-gameplay.jpg -->

<!-- SPLINE_RIVER_WIREFRAME: docs/images/gameplay/spline-river-wireframe.jpg -->

<!-- SPLINE_RIVER_GENERATION_GIF: docs/gifs/spline-river-generation.gif -->

<!-- SPLINE_RIVER_TECHNICAL_DIAGRAM: docs/architecture/spline-river-diagram.png -->

### Engineering Challenges & Solutions

| Challenge | Implementation and evidence |
| --- | --- |
| **Movement between network updates** | Interpolating anew on each packet ties motion to arrival timing. Level 1 Online buffers timestamped poses, advances a continuous guest playback clock and resets the buffer on authoritative snaps. The code establishes the smoothing behavior. A quantified improvement and final cross-network comparison remain unverified. [Snapshot code](source-examples/Networking/README.md) |
| **Two visibility rules in one scene** | A scene-wide setting would give both cameras the same information. The night environment binds view-specific shader inputs from each camera's active animal. Prior Editor evidence includes separate Fox and Monkey views. The captured comparison used different follow-camera poses. [Night environment](source-examples/Rendering/Animal-Visibility/README.md) |
| **Sharing a precise Fox Signal** | A local proximity preview is insufficient when each player has a different camera. Fox selects registered targets by range and pointer hit testing. The host validates the request and replicates the target ID and server-clock expiry. Two loopback Editor processes previously observed the same expiry and clearing for both host and guest Fox selections. The final Relay and touch paths still need acceptance. [Signal](source-examples/AnimalAbilities/Fox-Signal/README.md) · [Replication](source-examples/Networking/README.md) |
| **A physical seesaw with repeatable puzzle progression** | Animals and crates apply different loads at varying distances from the pivot. The weighted hinge, bounded loading bay and support carry let players stage crates as combined loads. Editor probes observed both players reach the upper exit with two loaded crates and rejected the tested single-load bypasses. Full final-route and peer verification remain open. [Controller](source-examples/PuzzleSystems/Seesaw/README.md) · [Play Mode checks](source-examples/PuzzleSystems/Seesaw/README.md) |
| **Water that changes the available route** | Wood inventory, dam slots and water motion must agree when a piece is added or reclaimed. The Sanctuary dam feeds the water volume and raft, with shared state managed by the host online. Earlier prototype acceptance was reported by the developer. Final Sanctuary two-peer and device checks remain open. [Sanctuary dam](source-examples/PuzzleSystems/Dam/README.md) |

## Technology Stack

| Area | Tools and versions |
| --- | --- |
| Engine and language | Unity **6000.6.8f1**, C# |
| Rendering | URP and Shader Graph **17.6.0**, custom shaders and URP renderer features |
| Online play | Netcode for GameObjects **2.13.3**, Unity Transport **6.6.0**, Multiplayer Services **2.4.1**, Authentication **3.8.0**, Services Core **1.18.0** |
| Input and interface | Input System **1.20.1**, uGUI **2.6.0** |
| Development and authoring | Unity Editor, JetBrains Rider, Blender, Meshy, Splines **2.9.2**, ProBuilder **6.1.4**, Terrain Tools **5.3.4**, Multiplayer Play Mode **3.0.0** |
| Version control | Git, Git LFS and GitHub |
| Platforms | Windows x64 has a formal adventure profile and earlier executable checks. Android is a mobile target with earlier ARM64 showcase APKs and physical-device testing pending. iOS has an historical prototype export profile. |

## Getting Started

Browse the [source example index](source-examples/README.md) for code, integration details and verification notes. The [spline river walkthrough](docs/architecture/SPLINE_RIVER.md) covers the geometry and editor workflow. For the playable game, see [Download & Play](#download--play) and the [player guide](docs/PLAYER_GUIDE.md). The full Unity project, services setup and imported assets are maintained separately.

## Controls

| Action | P1 / online keyboard | P2 split-screen keyboard | Touch HUD |
| --- | --- | --- | --- |
| Move | W A S D | Arrow keys | Joystick |
| Jump / Rabbit double jump | Space | Enter or Numpad Enter | Jump, then Jump again in the air |
| Interact / Ready | E | 0 or Numpad 0 | Contextual Interact / Ready |
| Orbit and zoom | Mouse drag and wheel | Numpad 8 / 2 / 4 / 6 to orbit, 9 / 3 to zoom | Drag and pinch |
| Pause | P or Esc | Shared | Pause control |

- **Fox Signal in Level 1:** Use Q or the Signal icon to toggle targeting, then click or tap a highlighted registered object from Fox's view.
- **Monkey:** Move against climbable vines and use Jump to release. On a rope, hold Interact to climb up, use Q or Right Shift to descend, and Jump to let go. Touch shows **Up** and **Down** in the rope context.
- **Otter:** In configured water, hold Space or Enter to dive and Q or Right Shift to surface according to your seat. On touch, use the up and down controls while swimming.
- **Beaver and Elephant:** Use Interact for wood pickup, animal exchange and Elephant's contextual Strike. For Beaver's dam, use Q or Right Shift to build in the relevant spot. The HUD shows the matching contextual icons.

## Development Journey

The design process connected player experience goals to technical implementation: complementary roles informed animal abilities, communication needs informed visibility and Fox Signal, and shared progression informed networked puzzle state.

The project began with a flood-rescue concept, literature and existing-game analysis, and an exploratory 16-response questionnaire. These informed requirements for non-combat cooperation, accessible interaction, animal-based problem solving and environmental learning. The academic development methodology was RAD. Graybox levels explored split-screen movement, the camera and cooperative mechanisms. Direct networking and then Relay sessions enabled online iteration. Animal mechanics, rigged visuals and animation were integrated alongside the Night Forest route, Sanctuary and editor authoring tools. Profiling and targeted Play Mode checks informed the rendering, HUD and puzzle passes before the academic showcase.

## Project Status & Future Development

**The FYP is complete.** The saved adventure scope is MainMenu, Night Forest (Level 1 in split screen or online), and the Animal Sanctuary. Earlier tutorial and mechanics scenes remain as prototypes and authoring references. Sanctuary's later chapter entrances are authored, with Levels 2 and 3 unavailable in the current adventure.

Recorded checks include local menu-to-Level 1 and staged completion-to-Sanctuary tests, scoped two-peer networking tests in earlier revisions, and Windows and Android showcase exports. The Alpha 1.1 Windows build passed a startup smoke test. The full final build route, final cross-network play and physical-device acceptance remain open. Further chapters and broader release validation are possible follow-on work.

| Future scope | Status |
| --- | --- |
| Riverside: Beaver and Otter story chapter | (In progress) Abilities available in Sanctuary; chapter unavailable. |
| Human Habitat: Elephant and Rabbit story chapter | (In progress) Abilities available in Sanctuary; chapter unavailable. |
| Animal Knowledge Journal and environmental learning content | (In progress) Academic design requirement; not verified as available in the alpha. |
| Expanded rescue progression, collectibles and Sanctuary activities | (In progress) Planned design scope. |
| Standalone tutorial chapter | (In progress) Earlier tutorial prototypes exist; not part of the saved adventure route. |
| Mobile distribution and representative-player evaluation | (In progress) Physical-device and broader player acceptance pending. |

## Credits & Acknowledgements

- **Chosh** led the project concept, game and level design, Unity development, systems and asset integration, and project playtesting.
- **TAR UMT** provided the academic context for the Final Year Project.
- **Art and audio** include imported environment assets, models, animations, fonts and audio, as well as Meshy-assisted assets prepared and integrated with Blender and Unity. Third-party assets retain their applicable terms. Asset-by-asset credits and redistribution permissions are pending review. See [third-party notices](THIRD_PARTY_NOTICES.md).
- **Tools and assistance** include the Unity packages listed above and ChatGPT/Codex assistance with implementation, Unity authoring, documentation and checks under the developer's direction.
