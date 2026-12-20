# Game Design Document

>**Game Design Document Outline**

*A game design document is a blueprint from which a game is to be built.  As such, every single detail necessary to build the game should be addressed.  The larger the team and the longer the design and development cycle, the more critical is the need.  For your purpose, the intent is to capture as much as possible of your design.  I want you to think big…bigger than what you are able to develop.  I also want you to be clear about what the software delivers and what the design entails.  My recommendation is that you define the ultimate game and then clarify what it is that you have developed.  If you are finding it too difficult to do that, you may produce too many documents.*

## Overview

### Game Concept
GoGo TCG is a 2-player tactical digital trading card game inspired by JoJo’s Bizarre Adventure, one piece, pokemon, and yugi oh. Players take on the role of Leaders like Jotaro Kujo or Dio Brando managing Arrow Shards to summon Units, arm Items, set face-down Traps, and awaken game-changing Stands to reduce their opponent’s Leader from 6 Life to 0.

### Genre
Turn-Based Digital Trading Card Game (TCG) / Strategy


### Target Audience
Primary: Fans of JoJo’s Bizarre Adventure and anime-style TCGs (e.g., One Piece Card Game, Yu-Gi-Oh!, Magic: The Gathering).

Secondary: Casual strategy gamers who enjoy quick, high-impact tactical matches with comeback mechanics.


### Game Flow Summary
Ultimate Vision: Players launch the game into a Main Menu, select play customize their 40-card deck in the Deck Builder, enter a match with an animated coin flip and mulligan phase, play until a Leader hits 0 Life, and return to a post-match rewards/rematch screen.

Current Prototype: Players load directly into a 2 player hotseat match in the browser. Both Leaders spawn with their starting abilities triggered automatically, players alternate turns via the End Turn button until one Leader reaches 0 Life, and a Win Panel declares the victor.







### Look and Feel

Ultimate Vision: Bold, high-contrast anime/manga aesthetic with dynamic cel-shaded card art, comic-book sound effect popups, screen-shake on heavy attacks.

Current Prototype: Clean, functional 3-column tabletop layout on a dark slate playmat. Cards use color-coded borders and backgrounds so players can identify card types at a glance. Gold for Leaders, Cyan for Arrow Shards, Purple for Stands, Blue for Units, Green for Items, Red for Traps. Also having a full-size Hover preview feature




## Gameplay and Mechanics

### Gameplay

#### Game progression

Ultimate Vision: HAving a rank system to climb ladder and get rewards for it

Current Prototype: Progression occurs within a single match as players ramp from 0 to 6 Arrow Shards, escalating from early game Unit skirmishes to late game Stand Awakenings and board wipes.



#### Mission/challenge Structure

Standard 1v1 head-to-head match structure.

#### Puzzle Structure

There really isnt a puzzle to the game but having a resource manager could be a puzzle for players to figure out.

#### Objectives

Primary Objective: Reduce the opponent’s Leader from 6 Life to 0 Life.

Secondary Objectives: Reach 6 Arrow Shards to awaken your Stand. Control the Field by destroying enemy Units with your own unit,items, and traps.

#### Play Flow

Setup: Both players start with 6 Life, their chosen Leader on the board, a shuffled 40-card deck, and a 5-card opening hand. Leader start abilities trigger automatically depending on the leader's ability.

Turn Start: Active player untaps all rested Arrow Shards, Units, and their Leader, and draws 1 card.

Main & Combat Phase: Active player may play up to 2 Arrow Shards per turn (max 6 on board), spend active Shards to play Units, Items, or face-down Traps, awaken/activate a Stand (at 6 Shards), and declare attacks.

Defense Step: When a Leader is attacked, the defender may sacrifice active Arrow Shards (-1000 attack power each) or take 1 Life damage.

Turn End: Active player clicks End Turn, unused armed Items reset, and control passes to the opponent.

### Mechanics

What are the rules to the game, both implicit and explicit.  This is the model of the universe that the game works under.  Think of it as a simulation of a world, how do all the pieces interact?  This actually can be a very large section.

#### Physics

As a 2D UI-based card game, there is no real-time physics simulation.

#### Movement

Cards move between discrete board zones (Deck → Hand → Field / Shard Zone / Item Zone / Stand Zone → Trash) via single-click interactions.

#### Objects

Leaders (0 Cost, 5000 Power, 6 Life): Permanent centerpiece cards with unique Turn 1 passives.

Arrow Shards (0 Cost): Mana cards played to the Shard Zone (max 2/turn, max 6 total). Rested to pay costs or sacrificed to block Leader damage.

Stands (6 Shards Required): Awakened once per game from Hand or Deck via the Awaken Stand button; grant a once-per-game Ultimate ability.

Units (1–6 Cost, 0–6000 Power): Played to the Field (max 6 cards) to attack or trigger on-play effects (Example: Treasure hunting, Search Goonie, Grave digger, Dolphines, Vampire Bat).

Items (1–6 Cost): Either Instant (Example: Steam Roller clears both fields, Dig searches for Shards) or Armed in the Item Zone (Example: The Mask +2000 Leader power, Throwing Knives / Bullet -2000 target power).

Traps (2–3 Cost): Placed face-down on the Field and triggered automatically example would be a  Barrier absorbs an incoming attack and goes to Trash).

#### Actions

Click Card in Hand: Play card to its designated zone (validates Shard cost, field limits, and turn limits).

Click Field Unit / Leader: Select as attacker.

Click Enemy Unit / Leader: Declare attack or apply a pending Item debuff.

Click Item / Stand in Zone: Arm Item buff/debuff or trigger Stand Ultimate.

UI Buttons: End Turn, Awaken Stand, Sacrifice 1 Shard (-1000), and Take 1 Damage.

Hover Card: Displays a full-size Hover Preview on the left side of the screen.





#### Combat

Attacking requires an upright card with power 

Trap Check: If the defender has a Barrier Trap on the Field, it automatically activates, absorbs the attack, and moves to Trash.

Power Comparison: If Attacker Total Power greater than or equal to the Target Total Power:

vs. Unit: Target Unit is KO'd and sent to Trash.

vs. Leader: If the defender has active Shards, the Defense Popup opens. Each sacrificed Shard permanently destroys that Shard and lowers incoming attack power by 1000. If attack power drops strictly below the Leader's power, the attack is blocked; otherwise, the Leader loses 1 Life.

Post Combat: Attacker rests (-90°), armed Items are consumed, and glass-cannon Units are sent to Trash.

#### Economy

The game's economy revolves around Arrow Shards. Because Shards serve double duty as offense and defense, players constantly weigh tempo against long term resource loss especially since reaching 6 Shards is required to awaken a Stand.

#### Screen Flow

Ultimate Vision: Title Screen → Main Menu → (Deck Builder | Settings | Matchmaking) → Game Board → Victory/Defeat Screen → Main Menu.

Current Prototype: itch.io WebGL Loader → Game Board (2-Player Hotseat) → (Defense Popup Overlay during Leader combat) → Win Panel Overlay.


### Game Options

Ultimate Vision: Resolution/fullscreen toggle,and turn timer settings.

Current Prototype: Browser Fullscreen toggle via the itch.io WebGL embed.


### Replay and Savings

Ultimate Vision: Cloud-saved player profiles, custom decklists, and match replay logs.

Current Prototype: Stateless browser sessions, refreshing the page resets the match with freshly shuffled decks.

### Cheats and Easter Eggs

There really isn't cheats in the card game but easter eggs would be linking it to the anime. 

## The Story, Setting, and Character

### Story and Narrative

No story and Narrative other than taking Insperation from the anime .

### Game World

#### General look and feel of the World

A stylized tabletop battle arena inspired by the dramatic, high-contrast color shifts of JoJo’s Bizarre Adventure.

#### Areas

A unified 3-column tactical playmat divided into mirrored zones for Player 1 (bottom) and Player 2 (top): Hand Zone, Field Zone, Shard Zone, Leader Zone, Item Zone, and Stand Zone.

### Characters

Jotaro Kujo-Player 1 Leader-Start Ability: Begins the match with 1 Arrow Shard already in play, enabling faster early tempo. 
Dio Brando	Player 2 Leader-Start Ability: Draws 1 extra card on Turn 1, giving him a card-advantage edge. 
## Levels

### Playing Levels

There is no levels in the game.

### Training level
Ultimate Vision: A guided 3-turn interactive tutorial teaching Shard placement, Combat/Defense math, and Stand Awakening.

Current Prototype: Not yet implemented right now players learn via the Hover Preview card descriptions and real-time Action Log feedback (Example: "Need 6 Shards to Awaken a Stand!", "Player 1 can't attack on Turn 1!").

## Interface

### Visual System

Camera Model: Fixed 2D camera on a UI Canvas.

HUD Elements:

Left Column: P1/P2 Hand Zones and the full-size Hover Preview Card.

Center Column: Mirrored Field, Shard, Leader, Item, and Stand zones, plus the Defense Popup overlay during Leader attacks.

Right Column: P1/P2 Life counters, Turn Indicator, On-Screen Action Log, Awaken Stand button, and End Turn button.


### Control System

Mouse-Only: Left-click to play cards, select attackers, choose targets, and press UI buttons. Hover over cards with the cursor to inspect it at full scale.

### Audio, Music, Sound Effects

Current Prototype: Silent (visual feedback only via Action Log, card rotation, and scaling).

### Help System

Current Prototype: Real-time rule enforcement messages printed directly to the Action Log whenever a player attempts an action they can't do.

## Artificial Intelligence

### Opponent and Enemy AI

Current Prototype: None of the matches have ai and only played by two human players in local hotseat mode.

### Non-combat and Friendly Characters
Not applicable to a 1v1 TCG.
### Support AI
Not applicable to a 1v1 TCG.

## Technical

### Target Hardware
Any desktop/laptop web browser supporting WebGL with a mouse.

### Development Hardware and Software (including game engine)
Game Engine: Unity (2D/UI & WebGL Build Support)

Programming Language: C# (Visual Studio)

Version Control & Hosting: Git / GitHub (source repository) and itch.io (WebGL browser hosting)

Core Scripts: Card.cs, CardDatabase.cs, DisplayCard.cs, PlayerDeck.cs, GameManager.cs

### Network requirements
No networking required after initial WebGL page load; runs 100% locally in the browser as 2-player hotseat.

## Game Art
Key assets, how they are being developed.
Current Prototype: An example layout from a youtube tutorial video with color-coded Image backgrounds, text fields for Name/Cost/Power/Description, and a black face-down overlay for hidden Traps.
