<div align="center">

<!-- HERO_BANNER: Insert docs/images/banner.png with alt text describing the two animals and their environment. -->
*Game banner coming soon.*

# Two Tails

**Two animals. Different abilities. One shared journey.**

A 3D cooperative puzzle adventure about two animals searching for their friends after a flood. Play side by side on one screen or join a private online room.

![Unity 6000.6.8f1](https://img.shields.io/badge/Unity-6000.6.8f1-252525)
![C sharp](https://img.shields.io/badge/Language-C%23-512BD4)
![Universal Render Pipeline](https://img.shields.io/badge/Rendering-URP-266A58)
![Netcode for GameObjects](https://img.shields.io/badge/Multiplayer-Netcode%20for%20GameObjects-17436B)

[Download & Play](#download--play) · [Demo](#gameplay-demo) · [Animals](#meet-the-animals) · [Architecture](#technical-architecture) · [Setup](#getting-started) · [Controls](#controls)

</div>

This portfolio presents the game's architecture and selected source examples. The complete Unity project is maintained separately. The examples do not provide a playable Unity checkout. Playable builds are distributed separately through GitHub Releases.

## Download & Play

**[Download Alpha 1.1 for Windows x64](https://github.com/ChoshXeno/Two-Tails-Demo/releases/download/v1.1.0-alpha/TwoTailsAlpha1.1.zip)** (306 MiB). See the [release notes](https://github.com/ChoshXeno/Two-Tails-Demo/releases/tag/v1.1.0-alpha) and [player guide](docs/PLAYER_GUIDE.md) for extraction, controls, and multiplayer setup.
The Alpha 1.1 ZIP passed an integrity check and a Windows startup smoke test. Full progression, independent online co-op and Android device testing remain unverified.

*Android download pending build and device validation.*

<!-- ANDROID_DOWNLOAD_URL: Link the approved APK if available. -->

## Gameplay Demo

**Gameplay video and clickable thumbnail coming soon.**
[See Download & Play](#download--play) for the current build status.

<!-- GAMEPLAY_DEMO_URL: Add a text link to the supplied demo video. -->
<!-- DEMO_THUMBNAIL: Link docs/images/demo-thumbnail.jpg to the same video. Alt text: Watch two players cooperate in Two Tails. -->

## About the Game

A flood scatters a group of animal friends across the forest. Two players set out to find them, crossing broken paths, working through flooded terrain and helping stranded animals. The game uses a cozy, stylized landscape to tell a story about friendship, wildlife rescue and disrupted habitats.

Two Tails was developed as a Final Year Project for the **Bachelor of Computer Science (Interactive Software Development)** at **Tunku Abdul Rahman University of Management and Technology (TAR UMT)**. It was designed for friends, couples and families to solve problems together.

## Core Features

- **Different views of the same forest.** Fox can see through the night masking. Monkey sees a smaller area around their character, plus light from the environment. Fox can mark nearby registered objects so their partner knows what to look for.
- **Different routes through the same puzzle.** Monkey climbs authored vines and traverses ropes. Players coordinate weighted crates, pressure plates and moving platforms to bring each other through the Night Forest.
- **Rescue and reunion.** The Level 1 route includes an Otter rescue, dialogue at checkpoints and a two-player finish that leads to the Animal Sanctuary.
- **A playable Sanctuary.** Exchange animals and try ability-dependent interactions around the dam, water and raft, drawbridge and mine entrance.
- **Two ways to play.** The adventure menu includes same-screen co-op with two cameras and online co-op with a lobby, animal selection and a private invitation code.

## Meet the Animals

Fox and Monkey are the Level 1 pair. All six animals can be controlled through exchanges in the Sanctuary. The Sanctuary gives the additional animals playable spaces for their abilities within the FYP scope.

| Animal | Where to play | Ability |
| --- | --- | --- |
| **Fox** | Level 1 and Sanctuary | In Level 1, sees more of the forest after dark and can use Fox Signal to call out nearby objects. |
| **Monkey** | Level 1 and Sanctuary | Climbs authored vine walls and grabs, climbs and swings on ropes where placed. |
| **Beaver** | Sanctuary | Collects wood and places or reclaims dam pieces. Dam progress changes the water level and affects the raft. |
| **Otter** | Sanctuary; also a Level 1 rescue character | Swims, dives and surfaces in configured water. |
| **Elephant** | Sanctuary | Uses strength for heavy interactions and can strike the authored mine barricade. Earlier heavy-block gap courses are prototypes. |
| **Rabbit** | Sanctuary | Uses a double jump and a smaller collision profile for low passages, including the mine entrance opening. |

*Individual character renders coming soon.*

<!-- FOX_CHARACTER_RENDER: docs/images/characters/fox.png; alt: Fox character render. -->
<!-- MONKEY_CHARACTER_RENDER: docs/images/characters/monkey.png; alt: Monkey character render. -->
<!-- BEAVER_CHARACTER_RENDER: docs/images/characters/beaver.png; alt: Beaver character render. -->
<!-- OTTER_CHARACTER_RENDER: docs/images/characters/otter.png; alt: Otter character render. -->
<!-- ELEPHANT_CHARACTER_RENDER: docs/images/characters/elephant.png; alt: Elephant character render. -->
<!-- RABBIT_CHARACTER_RENDER: docs/images/characters/rabbit.png; alt: Rabbit character render. -->

## Gameplay Showcase

| Scene or mechanic | Planned capture |
| --- | --- |
| Night Forest | Main gameplay screenshot and the forest route beside the river |
| Cooperative puzzle | Both players coordinating crates on the seesaw or the pressure-plate bridge |
| Multiplayer | Host and guest views from the same online session |
| Fox night vision and Fox Signal | Matched camera views at night and a short clip of a mark appearing for both players |
| Monkey traversal | Vine climbing or a rope transfer |
| Animal Sanctuary | Hub overview and Beaver's dam with Otter in the changing water |

*Gameplay captures coming soon.*

<!-- MAIN_GAMEPLAY_SCREENSHOT: docs/images/gameplay/night-forest.jpg; alt: Fox and Monkey on the Night Forest trail. -->
<!-- COOP_PUZZLE_SCREENSHOT: docs/images/gameplay/cooperative-seesaw.jpg; alt: Players using crates and the seesaw together. -->
<!-- MULTIPLAYER_SCREENSHOT: docs/images/gameplay/online-coop.jpg; alt: Host and guest views during the same online session. -->
<!-- NIGHT_VISION_SCREENSHOT: docs/images/gameplay/night-vision.jpg; alt: Matched views showing Fox and Monkey's different visibility. -->
<!-- FOX_SIGNAL_GIF: docs/gifs/fox-signal.gif; alt: Fox confirms a mark that appears for both players. -->
<!-- MONKEY_TRAVERSAL_GIF: docs/gifs/monkey-traversal.gif; alt: Monkey climbs or transfers between ropes. -->
<!-- SANCTUARY_SCREENSHOT: docs/images/gameplay/sanctuary.jpg; alt: Animals and paths in the Sanctuary hub. -->
<!-- ANIMAL_ABILITY_SCREENSHOT: docs/images/gameplay/dam-and-water.jpg; alt: Beaver's dam changes water access for Otter. -->
<!-- ENVIRONMENT_SCREENSHOT: docs/images/gameplay/river-route.jpg; alt: River, cliffs and route through Night Forest. -->

## Game Design & Human-Centred Design

Players start with complementary roles. Fox can describe a route or mark a landmark, while Monkey can reach places along vines and ropes. The forest then asks the pair to manage objects, operate mechanisms and reunite at shared checkpoints. Individual fall recovery brings each player back into the route, and both players confirm before leaving the level.

The storybook frames the flood and rescue. Terrain, darkness and changing water carry that theme into the puzzles. Context-sensitive interaction buttons and a landscape touch layout explore how the same mechanics can work with a keyboard or a phone screen. These are design choices implemented in the project.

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

The project began with a flood-rescue concept and Human-Centred Design goals for two-player communication. Graybox levels explored split-screen movement, the camera and cooperative mechanisms. Direct networking and then Relay sessions enabled online iteration. Animal mechanics, rigged visuals and animation were integrated alongside the Night Forest route, Sanctuary and editor authoring tools. Profiling and targeted Play Mode checks informed the rendering, HUD and puzzle passes before the academic showcase.

## Project Status & Future Development

**The FYP is complete.** The saved adventure scope is MainMenu, Night Forest (Level 1 in split screen or online), and the Animal Sanctuary. Earlier tutorial and mechanics scenes remain as prototypes and authoring references. Sanctuary's later chapter entrances are authored, with Levels 2 and 3 unavailable in the current adventure.

Recorded checks include local menu-to-Level 1 and staged completion-to-Sanctuary tests, scoped two-peer networking tests in earlier revisions, and Windows and Android showcase exports. The Alpha 1.1 Windows build passed a startup smoke test. The full final build route, final cross-network play and physical-device acceptance remain open. Further chapters and broader release validation are possible follow-on work.

## Credits & Acknowledgements

- **Chosh** led the project concept, game and level design, Unity development, systems and asset integration, and project playtesting.
- **TAR UMT** provided the academic context for the Final Year Project.
- **Art and audio** include imported environment assets, models, animations, fonts and audio, as well as Meshy-assisted assets prepared and integrated with Blender and Unity. Third-party assets retain their applicable terms. Asset-by-asset credits and redistribution permissions are pending review. See [third-party notices](THIRD_PARTY_NOTICES.md).
- **Tools and assistance** include the Unity packages listed above and ChatGPT/Codex assistance with implementation, Unity authoring, documentation and checks under the developer's direction.
