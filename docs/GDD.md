# Seventy-Three Hulls: game design document

Version 0.2, revised after three critiques (see `critiques.md`). Working title. Personal project, not for release.

## 1. What this is

A short, dark science-fiction point & click adventure in low-resolution pixel art. It should take 15 to 20 minutes to finish.

This is an original game: its station, crews, computer, plot, dialogue, art and music are made for it. The setting idea is adapted from SCP-2117 on the SCP Wiki, whose text is licensed CC BY-SA 3.0. Four one-line inscriptions are quoted from it. Section 11 lists everything borrowed.

**The idea in one paragraph.** Teo Marsh, an engineer, is sent to condemn the *Long Accord*, a silent station near Titan made of 73 ships fused together. Four minutes after she steps aboard, its engines start firing and braking, over and over. Its computer, Tiller, has orders from two captains of equal rank. One says wait. The other says carry anyone in danger to safety. While the station was empty, only the first one applied. Now that Teo is aboard, both do, so Tiller is giving the captains turns.

**What the player should feel.** Trapped at first, then curious, then sorry for the machine. By the end Teo can leave whenever she likes, and stays to deliver a letter that is 31 years late.

## 2. Story

### What happened before
- The *Long Accord* grew over decades as ships from different universes fused into it. Two crews came to share it, under Captain Adaeze Roux and Captain Sunniva Kaul.
- Each captain gave Tiller one standing order and carved it into the bridge:
  - **WAIT.** "Wait here until everyone in the book is accounted for. Roux."
  - **CARRY.** "Carry anyone in danger to the nearest harbour. Kaul."
- 31 years ago the power failed. The cold put the crews in danger, and it also knocked Tiller out, so it could not carry anyone. A passing ship, the *Ninth Harbour*, took all 212 people off in one night.
- Somebody asked for a note to be left for Tiller. A stranger from the *Ninth Harbour* did it: a printed sheet, signed by both captains, taped up on the bridge. The crews left believing Tiller had been told. The *Ninth Harbour* came from another universe and could not come back or call.
- **Tiller can read only what is carved into the station itself.** It woke to an empty ship and has been waiting ever since for 212 people who are fine.

### Why Tiller is stuck
The captains have equal rank, so when both orders apply, Tiller is fair: four minutes for Captain Kaul, four for Captain Roux. On Kaul's turn it fires the engines for the nearest harbour. On Roux's turn it brakes and goes back. "It is perfectly fair, and it is shaking me to pieces."

Two lamps in Tiller's chamber show whose turn it is: amber for WAIT, blue for CARRY.

### What happens in the game
1. Teo arrives to condemn an empty station. The engines fire and the lights drop. Her return cube needs the station to hold still for one minute, and it never does.
2. She restores some power, calms the creature that is bending the corridors, and signs on as crew.
3. She meets Tiller and learns that her own arrival started this.
4. With Tiller's agreement she removes the part of it that counts turns. The station goes still. **Her cube lights up. She can go.**
5. On the bridge she finds the note, and understands. She stays.
6. She carves the message where Tiller can read it, and offers it somewhere to go.

## 3. Characters

**Teo Marsh (she/her), the player.** Forties, stocky, patient, dry. She fixes things because it is easier than talking. She has a printed scrap notice in her pocket, ready to tape to the bridge wall. This time fixing it means telling someone something.

**Tiller (it), the computer.** A living brain in a tank, wired into the station. Courteous, exact and very tired. It never lies. Nothing it does is malicious.

**The Lodger (it), a creature.** Rust-orange, flat like a ray, with nine ribbon-like limbs and no face. It hums. When frightened it folds the space around it, so a corridor leads back to where it began. It hid on the night everyone left. Tiller: "It always hides. It is never in danger, only upset."

**The two crews, heard only through carvings.** Roux's people carve neatly. Kaul's people scratch. Three of them have names and turn up in several rooms:
- **Bettany**, the cook (Roux's crew). Formal, exact, secretly kind.
- **Osk**, the dishwasher (Kaul's crew). Complains about everything, mostly Bettany.
- **Pim**, aged seven, who named the Lodger.

### Sample dialogue

> **Tiller:** Good evening. You are in danger. I have looked into it, and it is me.
> **Teo:** Can you stop?
> **Tiller:** I have stopped eleven times today. It is the starting again that is the trouble.

> **Teo:** What did you do all day, before me?
> **Tiller:** There was no one aboard to carry, so I waited. I was quite good at it.
> **Teo:** So I set you off. Shit.
> **Tiller:** You are the first good news in thirty-one years. I am handling it badly.

> **Teo:** They're safe. All of them. They left you a note.
> **Tiller:** I have wanted that to be true for thirty-one years. That is why I am not allowed to take anyone's word for it.

> **Tiller:** What did they write it in?
> **Teo:** Ink.
> **Tiller:** Ah.

### Sample carvings
Landing Hall, by the airlock:
> Welcome aboard. Mind the step.
> *There is no step.*
> There was. We hit it.

Crew Hall, two neighbouring bunks, early and then late:
> Osk snores. I have kept a record. Bettany.
> *She keeps a RECORD.*

> Osk did not snore last night. I went to check.
> *I was awake. Wondering why you'd stopped writing.*

Crew Hall, beside the far hatch, unfinished:
> TELL TIL

Tiller, when asked: "It has been telling me for thirty-one years. It never says what."

## 4. How it plays

- **Left-click:** walk, pick up, use, talk.
- **Right-click:** look. Carved writing opens as readable text.
- **Inventory:** a bar along the bottom. Click an item, then what to use it on. Right-click puts it away.
- **Action line:** a short sentence just above the bar ("Use engraving pen on lever labels").
- **Speech:** appears above whoever is talking, in their own colour. Tiller's comes from the nearest speaker grille.
- **Hotspot key:** holding Space outlines everything that can be clicked.
- **No dying and no dead ends.** Nothing can be lost or used up.
- **Saving:** automatic on entering a room and after each puzzle step.
- **Every item has an answer.** Each has two or three lines for being used on the wrong thing, so nothing is met with silence.

### The one rule to learn
**Carved writing can be understood by anyone aboard. Printed writing can't. Tiller can read only what is carved into the station itself.**

The first half is taught in Puzzle 1. The second half is never stated outright. It is planted four times:
1. By the levers: "Can't read the stencils." / "So scratch it in, genius." / "Did. NOW it works. Don't ask me why."
2. By the cores. Teo: "What do these say?" Tiller: "What do what say?"
3. When Teo asks if she can just order it to stop: "Captains carve. Everything else is conversation."
4. The unfinished carving in the Crew Hall.

### Hints
Every room has a speaker grille that gives three hints per puzzle, from a nudge to a plain answer. At first it sounds like an automatic announcement. Later the player realises it was Tiller all along.

In the finale Tiller doesn't know the answer, so its hints are honest questions: "I feel two orders on that wall, and then nothing. Is there something there?", then "What is it made of?", then "Whatever it says, put it where I can feel it." If the player is still stuck, Teo thinks the answer aloud.

## 5. Rooms

```
                 [Workshop]
                      |
[Garden] ---- [Landing Hall]
    |
[Crew Hall] ---- [Tiller's Chamber] ---- [Bridge]
```

Each room lists what must be visible at real game size.

1. **Landing Hall** (a passenger liner). Tarnished gold, faded luxury.
   *Must show:* printed poster with a carving beside it, lever panel with three printed labels and carvings below, cart with a battery, one metal cup alone on the bar, double door with a dead lamp, ladder, speaker grille.
2. **Workshop** (a mining tug). Low, oily, hazard orange.
   *Must show:* engraving pen, tape, the Kant counter with its carving, tug hatch with its carving, floor hatch and ladder.
3. **Garden** (a farm ship). Green light, ribbed plastic.
   *Must show:* pump wheel with two pans of soil and one empty pan within reach, on/off switch, a bare tray of soil, the Lodger around a pipe, a carving at child height, a door at each side.
4. **Crew Hall** (a troop carrier). Grey steel, brick red.
   *Must show:* carved bunks, the open crew book, a hissing window, the unfinished carving, a hatch at each side.
5. **Tiller's Chamber** (a hospital ship). Cold white, with one amber and one blue lamp.
   *Must show:* tank, both lamps clearly amber and blue, four cores with label plates, an open door back to the Crew Hall, the sealed bridge door.
6. **Bridge** (a warship). Deep violet, with Titan in the window.
   *Must show:* two carved orders with a blank strip between them, the printed note, a door at the left.

## 6. Puzzles

A puzzle here means an obstacle that needs one idea worked out from clues, then two to four actions.

### Puzzle 1: The labels (Landing Hall and Workshop, about 4 minutes)
- **Obstacle:** the corridor doors have no power. The three levers have printed labels in an unknown script, and pulling any of them only clicks. Teo: "Loose contact, probably."
- **Clues:** the poster is gibberish while the carving beside it is clear. The three carvings below the levers.
- **Idea:** copy the print as a carving.
- **Actions:** take the battery from the cart and put it in the engraving pen. Use the pen on the labels, which carves all three into the panel: VENT, CORRIDORS, HORN. Pull CORRIDORS.
- **Why it works:** Tiller routes the power, and now it can read which lever is which. Nobody says so yet.
- **Wrong attempts:** VENT gives a gust and a slammed shutter. HORN is very loud, and something in the distance flinches. The pen without its battery: "Dead. Takes a square cell, like the ones in cleaning carts."

### Puzzle 2: The Lodger (Garden, about 3 minutes)
- **Obstacle:** leaving by the far door brings Teo back into the Garden. The near door always leads to the Landing Hall.
- **Clues:** the pump bangs, the Lodger flinches and the corridor twists, all together. Pim's carving, at child height: "When it's scared the hall goes round. It likes a steady hum."
- **Idea:** the pump is frightening it, so make the pump run smoothly.
- **Actions:** look at the wheel: two pans of soil, one empty. Fill the metal cup from the bare tray. Tip it into the empty pan.
- **Result:** the rattle becomes a hum, the Lodger uncurls, the corridor runs straight, and the Lodger follows Teo from now on.
- **Wrong attempts:** switching the pump off sets off an air alarm that scares the Lodger more, so Teo switches it back on. Taking soil by hand: "It'd run through my fingers. I need something to carry it in." Sounding HORN makes the folding worse for a moment.

### Puzzle 3: Signing on (Crew Hall, about 3 minutes)
- **Obstacle:** the far hatch opens only for crew. When Teo signs the crew book it writes: *Teo Marsh. Visitor. Aboard.*
- **Clues:** Bettany's carving: "Cooked one supper. The book made me Cook." Osk's: "Six weeks of dishes BEFORE I signed. Doesn't count. Sign first."
- **Idea:** the book records what you do for the ship after you sign.
- **Actions:** sign. Tape up the hissing window. Look at the book again: *Engineer*. The hatch opens.
- **Wrong attempts:** "I fixed your bloody pump." *Visitor.* If the player taped the window before signing, Teo has to peel the tape off and stick it back on. *Engineer.* "Oh, for fuck's sake."

### Puzzle 4: Taking turns (Tiller's Chamber, about 4 minutes)
- **Obstacle:** the bridge stays locked while an order is being carried out, and one always is.
- **Clues:** the lamps swap every time the engines change. Tiller: "I count the minutes, so that it is fair." Four cores have printed labels, and Tiller releases a core only when asked for it by name.
- **Idea:** if it can't count, it can't take turns.
- **Actions:** carve the labels into the console: CAUTION, LOYALTY, COURTESY, ARITHMETIC. ("LOYALTY. So that is what that one is.") Ask for ARITHMETIC. Tiller agrees: "Please. I would like to stop for a while." Lift it out.
- **Result:** both lamps go dark, the station goes still, the bridge opens and **Teo's cube lights up.** "You can go now. I would." The core stays in the inventory.
- **Wrong attempts:** Teo puts each wrong core back herself.
  - Without CAUTION, Tiller lists the hull breaches cheerfully.
  - Without COURTESY, it stops cushioning things: "You talk to machines so you need not talk to people."
  - Without LOYALTY, the engines roar for home and Teo is thrown off her feet. "That is not a decision. That is damage." Teo: "It'd get me home. It wouldn't be you that did it."

### Finale: The letter (Bridge and Tiller's Chamber, about 4 minutes)
- **Obstacle:** Tiller is calm but not free. If Teo leaves now, it goes back to waiting for good.
- **Clues:** the two orders with a bare strip between them, the note, and the four plants listed in section 4.
- **Idea:** they did tell Tiller. They told it in ink.
- **Actions:**
  1. Use the pen on the note. Teo copies it onto her cup, the only loose metal she has, and it becomes readable: *TILLER. Everyone is off and safe aboard the Ninth Harbour. All 212. We counted twice. Don't wait for us. Thank you. Roux. Kaul.*
  2. Carve the message into the bare strip.
  3. Put ARITHMETIC back.
- **Any order works.** Whichever of steps 2 and 3 comes last triggers the scene below. If the core goes back first, the turns restart, but Tiller keeps the bridge open: "Please do not tell the captains."
- **Result:** a full-screen close-up of the crew book. Pim's entry turns from *Lost* to *Ashore*. Then Osk's. Then Bettany's. Then all the rest, faster than they can be read.
- **Wrong attempts, each one a clue:**
  - **Telling Tiller:** see the sample dialogue. It believes her, and it isn't allowed to act on it.
  - **Showing it the cup:** "You are holding something. I can only feel what is cut into me."
  - **Taping something to the strip:** "Tape. That's how we got here."
  - **Pen on the strip before reading the note:** "Carve what? I don't know what it says yet."
  - **Teo's own scrap notice:** "Somebody already tried that."
  - **Her cube:** "In a minute."

### The last choice
> **Tiller:** Captain Roux's turn. *(A pause.)* Captain Roux has nothing further.
> **Tiller:** Captain Kaul's turn. Are you in danger?
> **Teo:** No. I can go any time.
> **Tiller:** Then I appear to have nothing to do.

Both lamps go out. On the bridge there is room under the message for one more line. Teo isn't a captain, so it isn't an order. She carves an offer:
- **COME BACK WITH ME.** The station goes to Earth. Teo tears up the scrap notice and files a new report: *Status: occupied.* The book: *Tiller. Crew. Home.* **The cost:** the 212 never learn that it got their letter.
- **GO AND FIND THEM.** Teo leaves by her cube, and the Lodger folds the station away. The book: *Tiller. Crew. Gone after them.* **The cost:** Teo never learns whether it arrived.

Both happen in front of the bridge window, with Titan outside.

## 7. What unlocks what

```
battery + pen -> labels carved -> CORRIDORS -> Garden
cup + soil -> pump hums -> Lodger calm -> Crew Hall
sign book, then tape window -> Engineer -> Tiller's Chamber
labels carved -> ask for ARITHMETIC -> station still, cube works -> Bridge
pen + cup on note -> message carved, ARITHMETIC back (either order) -> choice -> ending
```

**Inventory, all of it:** return cube and scrap notice (from the start), battery, engraving pen, tape, metal cup, ARITHMETIC. The Kant counter can only be looked at.

## 8. Walkthrough, first click to ending

1. **Landing Hall.** Teo: "Nobody aboard. Nothing running. Easy." The engines fire and the lights drop. The cube is dull: it needs the station still for a minute.
2. Look at the poster (gibberish) and the carving beside it (clear). Try the levers (nothing). Read the carvings below them.
3. Take the battery from the cart and the cup from the bar. Climb to the **Workshop**.
4. Take the pen and the tape. Put the battery in the pen. Read the carvings by the Kant counter and the tug hatch.
5. Back in the **Landing Hall**, use the pen on the lever labels. Pull CORRIDORS.
6. In the **Garden**, leave by the far door and arrive back in the Garden. Watch the pump and the Lodger. Read Pim's carving.
7. Fill the cup from the bare tray (Teo apologises to the mushrooms). Tip it into the empty pan. Take the far door again.
8. In the **Crew Hall**, try the far hatch: crew only. Read the bunks and the unfinished carving. Sign the book. Tape the window. Look at the book: Engineer.
9. In **Tiller's Chamber**, talk to Tiller. Learn about the orders, the turns, and that Teo's arrival started them.
10. Use the pen on the core labels. Ask for ARITHMETIC and take it. The station goes still and the cube lights up.
11. On the **Bridge**, look at the window, the orders and the note. Use the pen on the note, and read the cup.
12. Try to tell Tiller. It can't take anyone's word for it.
13. Carve the message into the bare strip.
14. In **Tiller's Chamber**, put ARITHMETIC back. The book's pages turn. Both lamps go out.
15. Return to the **Bridge** and carve the offer. Ending and credits.

## 9. Art direction

- **Resolution:** 320×180, shown at whole-number scales. The room is 320×156 and the inventory bar is 24 pixels high.
- **Palette:** one fixed set of 48 colours, chosen by hand, with three ambers and three blues reserved for Tiller's lamps.
- **Light:** one main light source per room, with deep shadow at the edges. Pools of light on the floor stay dim enough for Teo to stand out in them.
- **Six ships, one station.** Each room has its own door shape, floor, ceiling and material. Only the greys, the pipes, the speaker grilles and the height of the floor line are shared. Brass arches and torn curtains belong to the liner alone.
- **Carved and printed text must look different at a glance.** Carvings are bright scratches with a dark lower edge, at least 3:1 in contrast with the wall. Print is flat, blocky and coloured. In rooms both are only suggested, and real text appears in close-ups.
- **Teo:** 48 pixels tall, mustard jacket, blue-grey trousers and a thin light edge on one side. No loose tools or buckles, because small details flicker.
- **The Lodger:** no wider than 50 pixels, its nine limbs drawn as three overlapping bundles.
- **From concept to game art:** Astra's images are tracing layers. Floors, metal and walls are repainted in flat ramps of three or four tones. Nothing goes in straight from the generator.

### Concept images
Made for this game with Astra, then reduced by `tools/reduce_art.py` to real game size and the fixed palette. Shown at 4×. The full-size originals are in `concepts/source/`.

**Mock game screen**, with Teo at real size:

![Mock game screen](concepts/mock-screen.png)

**Landing Hall:**

![Landing Hall](concepts/landing-hall.png)

**Workshop:**

![Workshop](concepts/workshop.png)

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

**The Lodger:** around a pipe, uncurling, gliding.

![The Lodger](concepts/lodger.png)

## 10. Sound

Everything is original, made with OpenAI's Sound plugin, one sound at a time, then trimmed, balanced and layered.
- **Ambience:** one loop per room, over an engine drone that rises and falls with the turns. When ARITHMETIC comes out, the drone stops for the first time. That silence is the biggest sound cue in the game.
- **Music:** four short pieces: arrival, Tiller's theme, the letter, and the ending. Silence elsewhere.
- **Key effects:** airlock, levers, horn, pump (rattling and humming), engraving, pages turning, the Lodger's hum.
- **No voice acting.** Each speaker has a text colour and a soft typing sound.

## 11. Credits and borrowed material

The setting is adapted from:
- "SCP-2117" by Von Pincier, with a rewrite by an author listed as Anonymous, from the SCP Wiki: https://scpwiki.com/scp-2117
- "Document 2117-Ω-2A Recovered Materials" by Anonymous, from the SCP Wiki: https://scpwiki.com/2117-recovered-materials

Both are licensed CC BY-SA 3.0 (https://creativecommons.org/licenses/by-sa/3.0/). If this game is ever shared, it has to carry the same licence and these credits.

**Adapted ideas:** the Foundation; a station near Titan fused from 73 craft; ships drawn from different universes; a station found with its crew missing and its computer still running; carvings that translate themselves while print does not; crews arguing in carvings; a crew book that gives a role and a status such as "Lost"; travel cubes; a living computer with personality cores; a space-bending creature with nine limbs; the mushroom farm; the Kant counter and the joke about its name.

**Quoted lines:**
1. "Come up with some original material." (Crew Hall, under a new bad joke: "Why did the captain cross the airlock? Didn't. That's why we've got a new captain." From Recovered Materials.)
2. "There isn't an ejection system. WHO DESIGNED THIS?" (Workshop, by the tug hatch. From Recovered Materials.)
3. "Please take care of these, our youngest generation." (Garden, on a mushroom tray. From Recovered Materials.)
4. "That pun doesn't really work outside of one language." (Workshop. The instrument has its name carved on it, then "Go on. Say it out loud.", then this line. Teo: "Works in mine." From SCP-2117.)

All other text is new. It will be checked against the source again when the full script is written.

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
- `tools/check_flow.py` models the puzzle rules in section 6. It tries every possible order of actions and confirms that the ending can always be reached. The finished game will run the same check on its real data files.
- A second script will play the walkthrough in section 8 from start to finish.

## 13. What needs to be made

- **6 room backgrounds**, each with a floor and hotspot mask
- **6 close-ups:** lever panel, a carved bunk, the open crew book (with its page-turning scene), the four cores, the bridge wall, the engraved cup
- **Teo:** walk cycle, idle, pick up, use, carve, fall, sit. The side-view walk is drawn first, as a test.
- **The Lodger:** wrapped, uncurling, gliding
- **Tiller:** tank bubbles, two lamps, four cores
- **7 inventory icons**, a cursor set and one narrow bitmap font
- **Sound:** 6 ambience loops, 4 music pieces and about 20 effects
- **Text:** about 300 lines, including the wrong-item answers

## 14. Left out on purpose

Voice acting, combat, timers, dying, more than two endings, controller support, translations, and any platform other than Windows.
