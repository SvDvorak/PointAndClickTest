# Seventy-Three Hulls: game design document

Version 0.1, before critique. Working title. Personal project, not for release.

## 1. What this is

A short, dark science-fiction point & click adventure in low-resolution pixel art. It should take about 20 minutes to finish.

This is an original game with its own station, crew, computer, plot, art and music. The setting idea comes from SCP-2117 on the SCP Wiki, whose text is licensed CC BY-SA 3.0. Four one-line inscriptions are quoted from it and credited in section 11. Everything else is written for this game.

**The idea in one paragraph.** Teo Marsh, an engineer, is sent to inspect the *Long Accord*, a silent station near Titan made of 73 ships fused together. Four minutes after she steps aboard, it starts tearing itself apart. Its computer, Tiller, has two orders from two captains. One says to wait for the missing crew. The other says to take anyone in danger home. While the station was empty, only the first one mattered. Teo's arrival made them equal.

**What the player should feel.** Trapped at first, then curious, then sorry for the machine. The last puzzle should feel like delivering a letter 31 years late.

## 2. Story

### What happened before
- The *Long Accord* grew over decades as ships from different universes fused into it. Two crews ended up sharing it, under Captain Adaeze Roux and Captain Sunniva Kaul, who held equal rank.
- Each captain gave Tiller one standing order and carved it into the bridge:
  - **HOLD (Roux):** "Stay at this mooring until everyone in the book is accounted for."
  - **HOME (Kaul):** "If anyone aboard is in danger, take them to the nearest harbour."
- 31 years ago a passing ship, the *Ninth Harbour*, took everyone off safely in one night. They left Tiller a printed notice saying so and taped it up on the bridge.
- **Tiller can only read what is carved into the station.** Print and ink mean nothing to it. It never knew the notice was there, so it has been waiting ever since for 212 people who are fine.

### What happens in the game
1. Teo arrives to a calm, empty station. The engines fire, then brake, and the lights drop. Her return cube won't open while the station is moving.
2. She restores some power, calms the creature that is bending the corridors, and signs on as crew.
3. She meets Tiller and learns that her own arrival caused this.
4. She reaches the bridge, finds the notice, and understands.
5. She carves the message where Tiller can read it, and decides where the station goes next.

### Why Tiller is stuck
Tiller weighs each order by the number of people it concerns and how sure it is that they need help.
- **HOLD** concerns 212 people, but after 31 years Tiller is barely sure of any of them.
- **HOME** concerns one person, and Tiller is completely sure she is in danger.
- When the station drifts from its mooring, HOLD grows stronger. When it returns and the air worsens, HOME does. So it burns its engines, brakes, and burns again, draining the power that runs life support.

The player never sees numbers. Two lamps in Tiller's chamber, amber for HOLD and blue for HOME, show the balance.

## 3. Characters

**Teo Marsh (she/her), the player.** Forties, stocky, patient, dry. She fixes things because it is easier than talking. Short sentences. She swears when it is earned.

**Tiller (it), the computer.** A living brain in a tank, wired into the station. Courteous, exact and very tired. It apologises often and never lies. It is not a villain, and nothing it does is malicious.

**The Lodger (it), a creature.** Rust-orange and flat like a ray, with nine ribbon-like limbs and no face. It hums. When frightened it folds the space around it, so corridors lead back to where they began.

**The two crews, heard only through carvings.** Roux's people carve neatly and formally. Kaul's people scratch jokes and complaints. They bicker across the walls, and by the later rooms they are finishing each other's sentences.

### Sample dialogue

> **Tiller:** Good evening. You are in danger. I am sorry to say that I am the danger.
> **Teo:** Can you stop?
> **Tiller:** I have stopped eleven times today. It is the starting again that is the trouble.

> **Teo:** What was it like here before I came?
> **Tiller:** Quiet. There was no one aboard to save, so I waited. I was quite good at it.
> **Teo:** So this is my fault.
> **Tiller:** You are the first good news in thirty-one years. I am handling it badly.

> **Tiller:** They told me?
> **Teo:** They taped it to the wall.
> **Tiller:** I cannot read tape.
> **Teo:** No. I don't think they knew that.

## 4. How it plays

- **Left-click:** walk, pick up, use, talk.
- **Right-click:** look. Teo comments, and carved writing is read aloud in text.
- **Inventory:** a bar along the bottom. Click an item, then click what to use it on. Right-click puts it away.
- **Hotspot key:** holding Space outlines everything that can be clicked, so nobody has to hunt for pixels.
- **Hints:** every room has a speaker grille. Asking it gives three hints per puzzle, from a nudge to a plain answer. Before Teo meets Tiller, the voice is a faint automatic announcement. Afterwards the player realises who has been helping.
- **No dying and no dead ends.** Nothing can be lost, used up or broken for good. The danger is felt through sound, light and Teo's breathing.
- **Saving:** automatic on entering a room and after each puzzle step.

### The one rule to learn
**Carved writing can be understood by anyone. Printed writing cannot.** The player first uses this to read labels. In the finale it turns out to be the reason for the whole story: it is also the only writing Tiller can read.

## 5. Rooms

```
                 [Workshop]
                      |
[Garden] ---- [Landing Hall]
    |
[Crew Hall] ---- [Tiller's Chamber] ---- [Bridge]
```

1. **Landing Hall** (a passenger liner). Faded luxury, floating dust, a dead cleaning cart, a lever panel. Accent colour: tarnished gold.
2. **Workshop** (a mining tug). Low, oily and crowded. Engraving pen, metal tags, sealing tape, a strange instrument. Accent: hazard orange.
3. **Garden** (a farm ship). Racks of pale mushrooms around a rattling air pump. The Lodger is wrapped around the pipes. Accent: sickly green.
4. **Crew Hall** (a troop carrier). Bunks to the ceiling, every one carved. The crew book on a stand. A hissing window. Accent: brick red.
5. **Tiller's Chamber** (a hospital ship). A brain in a tall tank, two lamps, four removable cores. Accent: cold white, with amber and blue.
6. **Bridge** (a warship). Titan fills the window. Two carved orders, a blank strip of wall between them, and a sheet of paper taped up at the side. Accent: deep violet.

## 6. Puzzles

A puzzle here means an obstacle that needs one idea worked out from clues, then two to four actions.

### Puzzle 1: The labels (Landing Hall and Workshop, about 3 minutes)
- **Obstacle:** the corridor doors have no power. The lever panel has three levers with printed labels in an unknown script.
- **Clues:** a printed poster is gibberish while the carving beside it is perfectly clear. By the levers, two carvings: "Can't read the stencils." and below it, "So scratch it in, genius."
- **Idea:** copy the print as a carving and it becomes readable.
- **Actions:** take the battery from the cleaning cart and put it in the engraving pen. Use the pen on the lever labels, which copies them onto metal tags. They read VENT, CORRIDORS and HORN. Pull CORRIDORS.
- **Wrong attempts:** VENT gives a gust and a slammed shutter. HORN is very loud, and something in the distance flinches. Both levers spring back.

### Puzzle 2: The Lodger (Garden, about 3 minutes)
- **Obstacle:** leaving the Garden by the far door brings Teo back in through the near one.
- **Clues:** the corridor twists each time the pump bangs, and the Lodger flinches with it. A carving at child height: "When it's scared the hall goes round. It likes a steady hum."
- **Idea:** the creature is frightened of the pump, so make the pump run smoothly.
- **Actions:** look at the pump, whose wheel has three pans, two full of soil and one empty. Take the cup from the Landing Hall and fill it at a mushroom tray. Tip it into the empty pan.
- **Result:** the rattle becomes a hum, the Lodger uncurls, and the corridor runs straight. The air improves slightly. The Lodger follows Teo from now on.
- **Wrong attempts:** switching the pump off makes the air alarm sound, and Teo switches it back on. Pulling HORN again makes the folding worse for a moment.

### Puzzle 3: Signing on (Crew Hall, about 3 minutes)
- **Obstacle:** the door to Tiller's Chamber opens only for crew. Teo signs the crew book and it writes: *Teo Marsh. Visitor. Aboard.*
- **Clues:** bunk carvings: "Cooked one supper. Book made me Cook." and "Six weeks of dishes BEFORE I signed. Doesn't count. Sign first."
- **Idea:** the book records what you do for the ship after signing.
- **Actions:** sign the book. Fetch the sealing tape from the Workshop. Seal the hissing window. The book now reads *Engineer*, and the door opens.
- **Wrong attempts:** sealing the window before signing works, but the book still says Visitor. A second, smaller leak then starts nearby, so the player is never stuck.

### Puzzle 4: The undecided door (Tiller's Chamber, about 3 minutes)
- **Obstacle:** the bridge is sealed. Tiller explains: "It locks while I am deciding. I have been deciding since you arrived."
- **Clues:** that line, and four cores with printed labels, which the pen can copy: CAUTION, LOYALTY, COURTESY and ARITHMETIC. The two lamps show the balance.
- **Idea:** Tiller can't be made to decide yet, but it can be stopped from comparing.
- **Actions:** copy the labels. Ask Tiller's permission. Pull ARITHMETIC. Both lamps go dark, the station goes still, and the door opens.
- **Wrong attempts:** without CAUTION, Tiller cheerfully reports the hull breaches. Without COURTESY, it says what it thinks of her. Without LOYALTY, the amber lamp dies and the engines roar, and Tiller begs her to put it back: "That is not a decision. That is damage." Each core goes back in by itself.

### Finale: The letter (Bridge, Crew Hall and Tiller's Chamber, about 4 minutes)
- **Obstacle:** Tiller is calm but can't choose, and the air is nearly gone.
- **Clues:** the two carved orders. The taped notice, unreadable until copied, which says: *TILLER. Everyone is off and safe aboard the Ninth Harbour. All 212. Don't wait for us. Thank you.* Tiller says it has never seen any notice.
- **Idea:** Tiller can't read print. Carve it.
- **Actions:** use the pen on the notice to read it. Carve the message into the blank strip under HOLD. Put ARITHMETIC back so Tiller can weigh what it has learned.
- **Result:** in the crew book, 212 entries turn from *Lost* to *Ashore*, one after another. The amber lamp goes out.
- **Wrong attempts:** carving before returning the core works, but Tiller says, "I can see that it matters. I cannot see how much." Returning the core first restarts the lurching, and the bridge stays open because Teo wedges the door.

### The last choice
Tiller asks Teo for an order, the first in 31 years. She carves one of two:
- **HOME:** the station takes her to Earth. Tiller asks what it should do afterwards. "Whatever you like."
- **AFTER THEM:** Teo leaves by her cube. The Lodger folds the station away to find the *Ninth Harbour*, and one new line appears in the book: *Tiller. Crew. Aboard.*

Neither is the "right" ending.

## 7. What unlocks what

```
battery -> engraving pen -> labels read -> CORRIDORS lever -> Garden
cup + soil -> pump hums -> Lodger calm -> Crew Hall
sign book + tape on window -> Engineer -> Tiller's Chamber
pen on cores -> pull ARITHMETIC -> Bridge
pen on notice -> carve message + return ARITHMETIC -> last choice -> ending
```

The engraving pen and tape stay in the inventory to the end. The game is mostly a straight line, which suits its length.

## 8. Walkthrough, first click to ending

1. **Landing Hall.** Teo steps out of a wall of light. Look around. The engines fire, the lights drop, and the return cube goes dull in her hand.
2. Look at the poster (gibberish) and the carving next to it (clear). Look at the levers and the two carvings beside them.
3. Take the battery from the cleaning cart and the cup from the bar. Go up to the **Workshop**.
4. Take the engraving pen, the metal tags and the sealing tape. Put the battery in the pen.
5. Back in the **Landing Hall**, use the pen on the lever labels. Pull CORRIDORS. The doors open.
6. Enter the **Garden**. Walk out through the far door and arrive back in the Garden. Look at the Lodger, the pump and the low carving.
7. Fill the cup with soil and tip it into the empty pan. The pump hums and the Lodger uncurls. Take the far door again.
8. In the **Crew Hall**, try the next door: crew only. Read the bunks. Sign the book. Seal the window with the tape. Look at the book again: Engineer. The door opens.
9. In **Tiller's Chamber**, talk to Tiller. Learn about the two orders and that Teo's arrival caused the deadlock. Ask about the bridge.
10. Use the pen on the core labels. Ask permission, then pull ARITHMETIC. The station goes still.
11. On the **Bridge**, look at the window, the two orders and the notice. Use the pen on the notice. Teo sits down for a moment.
12. Carve the message into the blank strip.
13. Return to **Tiller's Chamber** and put ARITHMETIC back. Tiller reads. Through the open door, the book's pages begin to turn.
14. Talk to Tiller. Carve the last order. Ending and credits.

## 9. Art direction

- **Resolution:** 320×180, shown at whole-number scales. The room is 320×156 and the inventory bar is 24 pixels high.
- **Palette:** 48 colours for the whole game: 32 shared (cold greys, blue-blacks, skin and rust) and 16 for room accents.
- **Light:** one main light source per room, with deep shadow at the edges. Clickable things sit in the light.
- **Mixed ships:** each room is a different ship, so shapes change sharply (curved brass, square steel, white tile). The shared greys and the same light direction hold them together.
- **Carved and printed text must look different at a glance.** Carvings are bright scratches with a dark lower edge. Print is flat, blocky and coloured.
- **Teo:** 48 pixels tall, with a mustard work jacket so she stands out in every room. Eight-frame walk cycle in three directions, with left and right mirrored.
- **The Lodger:** moves as a few overlapping ribbons, animated in six frames.
- **From concept to game art:** Astra's images are references. A script reduces them to size and palette, then each one is cleaned up by hand-placed edits. Nothing goes in straight from the generator.

### Concept images
Made for this game with Astra, then reduced by `tools/reduce_art.py` to 320×156 (rooms) or 48 pixels tall (Teo), using one shared 48-colour palette. Shown at 4×. The full-size originals are in `concepts/source/`.

**Mock game screen**, with Teo at real size:

![Mock game screen](concepts/mock-screen.png)

**Landing Hall** (also the style reference for the others):

![Landing Hall](concepts/landing-hall.png)

**Garden:**

![Garden](concepts/garden.png)

**Crew Hall:**

![Crew Hall](concepts/crew-hall.png)

**Tiller's Chamber:**

![Tiller's Chamber](concepts/chamber.png)

**Bridge:**

![Bridge](concepts/bridge.png)

**Teo Marsh:**

![Teo Marsh](concepts/teo.png)

**The Lodger**, frightened and calm:

![The Lodger](concepts/lodger.png)

## 10. Sound

Everything is original, made with OpenAI's Sound plugin, one sound at a time, then trimmed, balanced and layered.
- **Ambience:** one loop per room, over a shared engine drone that rises and falls with the station's lurching.
- **Music:** four short pieces: arrival, Tiller's theme, the letter, and the ending. Silence elsewhere.
- **Key effects:** airlock, levers, horn, pump (rattling and humming), engraving, pages turning, the Lodger's hum.
- **No voice acting.** Each speaker has a text colour and a soft typing sound.

## 11. Credits and reused text

The setting is adapted from:
- "SCP-2117" by Von Pincier, with a rewrite by an author listed as Anonymous, from the SCP Wiki: https://scpwiki.com/scp-2117
- "Document 2117-Ω-2A Recovered Materials" by Anonymous, from the SCP Wiki: https://scpwiki.com/2117-recovered-materials

Both are licensed CC BY-SA 3.0 (https://creativecommons.org/licenses/by-sa/3.0/). If this game is ever shared, it has to carry the same licence and these credits.

**Adapted ideas:** a station of 73 fused ships near Titan, carvings that translate themselves, a crew book that assigns roles, travel cubes, a living computer with personality cores, a space-bending nine-limbed creature, and arguments carved into walls.

**Quoted lines:**
1. "Come up with some original material." (Crew Hall, under a bad joke. From Recovered Materials.)
2. "There isn't an ejection system. WHO DESIGNED THIS?" (Workshop, inside the tug's cab. From Recovered Materials.)
3. "Please take care of these, our youngest generation." (Garden, on a mushroom tray. From Recovered Materials.)
4. "That pun doesn't really work outside of one language." (Workshop, under a new carving inviting the reader to say the name of the Kant counter out loud. From SCP-2117.)

All other text in the game is new.

## 12. Technical design

### Tested on this PC
A small MoonWorks program ran on 29 December 2026 and did the following:
- opened a 1280×720 window using Vulkan on the Radeon RX 9070
- drew a 320×180 picture in memory, uploaded it and scaled it up without blur, taking 0.14 ms per frame on average over 127 frames
- turned a click at window position 800,480 into game position 200,120, as expected
- loaded and played a WAV file, at zero volume, so playback was reported but not heard
- drew text from a small bitmap font

**Not tested yet:** fullscreen, other window sizes, a real mouse click by hand, audible sound, and long sessions.

### Structure
- **Engine:** MoonWorks, built from source at commit `afc877c` (19 November 2026), on .NET 9. The ready-made Windows libraries date from June 2025. They worked in the test, and both versions will be kept in the project so an update can't break it.
- **Drawing:** the game paints every frame into its own 320×180 image, and MoonWorks only scales it up. This needs no custom shaders, and keeps every pixel on the grid.
- **Game rules kept apart from drawing:** rooms, items and puzzle steps live in data files, with a small rules engine that runs without a window.
- **Walking:** each room has a hidden mask image marking the floor and the clickable areas.
- **Saving:** one JSON file in the user's app data folder.

### Automatic checks
- A script plays the walkthrough in section 8 from start to finish.
- A second script tries every possible order of actions and confirms the ending can always be reached. This is what backs up the "no dead ends" promise.

## 13. What needs to be made

- 6 room backgrounds, each with a floor and hotspot mask
- Teo: walk, idle, pick up, use, carve, sit
- The Lodger: curled, uncurling, following
- Tiller: tank, bubbles, two lamps, four cores
- About 8 inventory icons, a cursor set and one bitmap font
- 6 ambience loops, 4 music pieces and about 20 effects
- About 250 lines of text

## 14. Left out on purpose

Voice acting, combat, timers, dying, more than two endings, controller support, translations, and any platform other than Windows.
