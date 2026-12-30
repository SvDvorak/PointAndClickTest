# Seventy-Three Hulls: game design document

Version 0.3, revised after two rounds of review (see `critiques.md`). Written while the game was being made; see the README for how it turned out.

## 1. What this is

A short, dark science-fiction point & click adventure in low-resolution pixel art. It should take 15 to 20 minutes to finish.

**Tone.** Dark and lonely, serious and tense. Never jaunty. The only humour is people coping.
- **Carvings** may be funny, because whoever cut them is gone. Each joke leaves a chill or an ache.
- **Tiller** never jokes. If a line sounds funny, it is only honest and worn out.
- **Teo** jokes when she is frightened or ashamed: short, dry, and less often as she goes deeper.
- **Once she reaches the bridge, nobody jokes.**
- **Art:** heavy shadow, dull colour, decay, one small pool of light per room. Teo looks tired. Nothing is clean, cosy or pretty. What the player must click still stands out, and so does the lit one of Tiller's two lamps.
- **Sound:** long quiet, broken by the engines.

This is an original game: its station, crews, computer, plot, dialogue, art and music are made for it. The setting idea is adapted from SCP-2117 on the SCP Wiki, whose text is licensed CC BY-SA 3.0. Four one-line inscriptions are quoted from it. Section 11 lists everything borrowed.

**The idea in one paragraph.** Teo Marsh, an engineer, is sent to condemn the *Long Accord*, a silent station near Titan made of 73 ships fused together. Four minutes after she steps aboard, its engines start firing and braking, over and over. Its computer, Tiller, has orders from two captains of equal rank. One says wait. The other says carry anyone in danger to safety. While the station was empty, only the first one applied. Now that Teo is aboard, both do, so Tiller is giving the captains turns.

**What the player should feel.** Alone and afraid at first, then uneasy, then sorry for the machine. By the end Teo can leave whenever she likes, and stays to deliver a letter that is 31 years late.

## 2. Story

### What happened before
- The *Long Accord* grew over decades as ships from different universes fused into it. Two crews came to share it, under Captain Adaeze Roux and Captain Sunniva Kaul.
- Each captain gave Tiller one standing order and carved it into the bridge:
  - **WAIT.** "Wait here until everyone in the book is accounted for. Roux."
  - **CARRY.** "Carry anyone in danger to the nearest harbour. Kaul."
- 31 years ago the power failed. The cold put the crews in danger, and it also knocked Tiller out, so it could not carry anyone. A passing ship, the *Ninth Harbour*, took all 212 people off in one night.
- Somebody asked for a note to be left for Tiller. A stranger from the *Ninth Harbour* did it: a printed sheet, signed by both captains, taped up on the bridge. The crews left believing Tiller had been told. The *Ninth Harbour* came from another universe and could not come back or call.
- **Tiller can read only what is carved into the station itself.** It woke to an empty ship and has been waiting ever since for 212 people who were saved, and who thought it knew.

### Why Tiller is stuck
The captains have equal rank, so when both orders apply, Tiller is fair: four minutes for Captain Kaul, four for Captain Roux. On Kaul's turn it fires the engines for the nearest harbour. On Roux's turn it brakes and goes back. "It is perfectly fair, and it is shaking me to pieces." The hull had eight breaches when Teo came aboard. It has nine by the time she reaches Tiller.

Two lamps in Tiller's chamber show whose turn it is: amber for WAIT, blue for CARRY.

### What happens in the game
1. Teo arrives to condemn an empty station. For half a minute it is only dark and quiet. Then the engines fire and the lights drop. Her return cube needs the station to hold still for one minute, and it never does.
2. She restores some power, calms the creature that is bending the corridors, and signs on as crew.
3. She meets Tiller and learns that her own arrival started this.
4. With Tiller's agreement she removes the part of it that counts turns. The station goes still. **Her cube lights up. She can go.**
5. On the bridge she finds the note, and understands. She stays.
6. She carves the message where Tiller can read it, and offers it somewhere to go.

## 3. Characters

**Teo Marsh (she/her), the player.** Forties, stocky, patient, dry. She fixes things because it is easier than talking. She has a printed scrap notice in her pocket, ready to tape to the bridge wall. This time fixing it means telling someone something.

**Tiller (it), the computer.** A living brain in a tank, wired into the station. Courteous, exact and very tired. It never lies. Nothing it does is malicious.

**The Lodger (it), a creature.** Rust-orange, flat like a ray, with nine ribbon-like limbs and no face. It hums. When frightened it folds the space around it, so a corridor leads back to where it began. When it is happy it can fold much more than a corridor. It hid on the night everyone left. Tiller: "It always hides. It is never in danger, only upset."

**The two crews, heard only through carvings.** Roux's people carve neatly. Kaul's people scratch. Three of them have names and turn up in several rooms:
- **Bettany**, the cook (Roux's crew). Formal, exact, secretly kind.
- **Osk**, the dishwasher (Kaul's crew). Complains about everything, mostly Bettany, and stopped sleeping when she stopped writing.
- **Pim**, aged seven, who named the Lodger.

### Sample dialogue

> **Tiller:** Good evening. You are in danger, and I am the cause. I am sorry.
> **Teo:** Can you stop?
> **Tiller:** Yes. When each turn is over. Then it is the other captain's turn, and I must start again.

> **Teo:** What did you do, before me?
> **Tiller:** There was no one to carry, so I waited. Each evening I called the names. I left a gap after each one.
> **Teo:** So I set you off. Shit.
> **Tiller:** For thirty-one years I had no one to help. I am out of practice.

> **Teo:** They're safe. All of them. They left you a note.
> **Tiller:** I have wanted that to be true for longer than I can count. That is why I am not allowed to take anyone's word for it.

> **Tiller:** What did they write it in?
> **Teo:** Ink.
> **Tiller:** Ah.

### Sample carvings
Landing Hall, by the airlock:
> Welcome aboard. Wait here and someone will meet you.
> *Waited two days.*
> Sorry. We had stopped expecting anyone.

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
- **Speech:** appears above whoever is talking, in their own colour, wrapped to short lines. It waits for a click. Tiller's comes from the nearest speaker grille.
- **Choices:** in conversations and at the ending, a short list replaces the inventory bar.
- **Close-ups:** fill the screen and pause the room behind them.
- **Scenes** can be skipped with Escape.
- **Menus:** a title screen (new game, continue, quit) and one pause panel (volume, fullscreen, back to title).
- **Hotspot key:** holding Space outlines everything that can be clicked.
- **No dying and no dead ends.** Nothing that is still needed can be lost.
- **Saving:** automatic on entering a room and after each puzzle step. The previous save is kept as a spare.
- **Every item has an answer.** Each has two or three lines for being used on the wrong thing, so nothing is met with silence. Every prop has its own description.
- **People and books keep up with events.** Every topic and close-up has a new version once the story moves past it. Nobody repeats something they now know is wrong.

### The one rule to learn
**Carved writing can be understood by anyone aboard. Printed writing can't. Tiller can read only what is carved into the station itself.**

The first half is taught in Puzzle 1. The second half is never stated outright. It is planted four times:
1. By the levers: "Can't read the stencils." / *Scratch your own in. Worked for me.* / "Did. It works. I don't like how fast it answered."
2. By the cores. Teo: "What do these say?" Tiller: "What do what say?"
3. When Teo asks if she can just order it to stop: "Captains carve. Everything else is conversation."
4. The unfinished carving in the Crew Hall.

### Hints
Every room has a speaker grille that gives three hints per puzzle, from a nudge to a plain answer. At first it sounds like a flat automatic announcement: "Corridor power is off. The switches are not marked." Later the player realises it was Tiller all along.

In the finale Tiller doesn't know the answer, so its hints are honest questions: "One order on that wall, then another, and then nothing. Is there something there?", then "What is it made of?", then "Whatever it says, put it where I can feel it." If the player is still stuck, Teo looks at the place that matters: "Bare metal, between the orders. Somebody left room." Hints follow what has actually been done: taping the window before signing, for example, has its own.

## 5. Rooms

```
                 [Workshop]
                      |
[Garden] ---- [Landing Hall]
    |
[Crew Hall] ---- [Tiller's Chamber] ---- [Bridge]
```

Each room lists what must be visible at real game size, and one sign that people left.

1. **Landing Hall** (a passenger liner). Tarnished brass, torn curtains, dust. *People left:* one cup on a wiped bar.
   *Must show:* printed poster with a carving beside it, lever panel with three printed labels and carvings below, cart with a battery, the metal cup, a carving on the bar, double door with a dead lamp, ladder, speaker grille.
2. **Workshop** (a mining tug). Low, cold and oily, with worn hazard stripes. *People left:* tools put down in the middle of a job.
   *Must show:* engraving pen, tape, the Kant counter with its carving, tug hatch with its carving, floor hatch and ladder.
3. **Garden** (a farm ship). Rot, dead ivy, one sickly lamp. *People left:* trays nobody has picked.
   *Must show:* pump wheel with two pans of soil and one empty pan within reach, on/off switch, a bare tray of soil, the Lodger around a pipe, a carving at child height, a door at each side.
4. **Crew Hall** (a troop carrier). Cold steel, one lit bunk among dark ones. *People left:* dragged blankets, one boot, one bed neatly made.
   *Must show:* the carved bunk, the open crew book, a window hissing from its crack, the unfinished carving by the far hatch, a hatch at each side.
5. **Tiller's Chamber** (a hospital ship). Stained grey tile and a murky tank. *People left:* a trolley with its cloth still on it.
   *Must show:* tank, two lamps with only one lit at a time, four cores with label plates, an open door back to the Crew Hall, the sealed bridge door.
6. **Bridge** (a warship). Near-black violet, dead consoles, Titan dim in the window. *People left:* an empty captain's chair.
   *Must show:* two carved orders with a blank strip between them, the printed note, a door at the left.

### Mood, room by room
| Where | Should feel | How |
|---|---|---|
| Landing Hall | Unease | Half a minute of quiet control before the engines fire. The speaker calls names to nobody, as text with a soft chime, and leaves a gap after each: "Pim." ... "Osk." ... "Bettany." |
| Workshop | The last laugh, going cold | After the Kant counter joke, two seconds of empty room and a groan from the hull. One burn hits here. The lamp drops out, and something below tears. |
| Garden | Dread, then pity | The first time the corridor returns her: no line, no music. The second time Teo says only "No." Tenderness starts at Pim's carving. |
| Crew Hall | Grief | First look at the book. Teo: "Two hundred and twelve names. Every one says Lost." At TELL TIL she says nothing. |
| Tiller's Chamber | Tense, then still | When ARITHMETIC comes out: five seconds with no text, sound or music. |
| Bridge | Silence | No line on entry. The player finds the note alone. |
| After the letter | Release, then quiet | The letter has its own music, which starts as Tiller calls the first names. When it ends there is none until the offer is carved. The last book entry stays up for nine seconds, or until a click. The credits start in silence. |

**Jokes allowed:** two each in the Landing Hall, Workshop and Crew Hall, one from Teo in Tiller's Chamber, none in the Garden and none from the Bridge onward.

**The burns** come about once a room visit and are never announced in text. The room tilts, loose things slide and the hull groans, a little worse each time.

## 6. Puzzles

A puzzle here means an obstacle that needs one idea worked out from clues, then two to four actions.

### Puzzle 1: The labels (Landing Hall and Workshop, about 4 minutes)
- **Obstacle:** the corridor doors have no power. The three levers have printed labels in an unknown script, and pulling any of them only clicks. Teo: "Nothing. And I've no idea which one I pulled."
- **Clues:** the poster is gibberish while the carving beside it is clear. The three carvings below the levers.
- **Idea:** copy the print as a carving.
- **Actions:** take the battery from the cart and put it in the engraving pen. Use the pen on the labels, which carves all three into the panel: VENT, CORRIDORS, HORN. Pull CORRIDORS.
- **Why it works:** Tiller routes the power, and now it can read which lever is which. Nobody says so yet.
- **Wrong attempts:** VENT gives a gust and a slammed shutter. HORN is very loud, and somewhere close by something large moves. Battery on the door: "It's fed from that lever panel." Pen on the scrap notice: "It doesn't need to be any more final." The pen without its battery, on anything: "The pen's dead. It takes a square cell, like the ones in cleaning carts." The pen on the welded tug hatch: "This scratches steel. It won't open it."

### Puzzle 2: The Lodger (Garden, about 3 minutes)
- **Obstacle:** leaving by the far door brings Teo back into the Garden. The near door always leads to the Landing Hall.
- **Clues:** the pump bangs, the Lodger flinches and the corridor twists, all together. Pim's carving, at child height: "When it's scared the hall goes round. It likes a steady hum. Pim, 7."
- **Idea:** the pump is frightening it, so make the pump run smoothly.
- **Actions:** look at the wheel: two pans of soil, one empty. Fill the metal cup from the bare tray. Tip it into the empty pan.
- **Result:** the rattle becomes a hum, the Lodger uncurls and comes down to lean on Teo for a moment, the corridor runs straight, and the Lodger follows Teo from now on. It hovers somewhere in every room after this one, and can be touched and asked about.
- **Wrong attempts:** switching the pump off sets off an air alarm that scares the Lodger more, so Teo switches it back on. Taking soil by hand: "It'd run through my fingers. I need something to carry it in." Sounding HORN from the Landing Hall is answered by a deep shudder from the Garden.

### Puzzle 3: Signing on (Crew Hall, about 3 minutes)
- **Obstacle:** the far hatch opens only for crew. When Teo signs the crew book it writes: *Teo Marsh. Visitor. Aboard.*
- **Clues:** Bettany's carving: "I cooked one supper, and the book wrote Cook. I had not been anything for some time." Osk's: "Six weeks of dishes BEFORE I signed. Book said Visitor. So I washed them all AGAIN. Sign first, or you were never here."
- **Idea:** the book records what you do for the ship after you sign.
- **Actions:** sign, which is a choice of its own so that nobody does it by accident. Tape up the hissing window. The hiss stops. Across the room a pen starts to scratch: the book is writing *Engineer*. The hatch unlocks.
- **Wrong attempts:** "I fixed your bloody pump." *Visitor.* If the player taped the window before signing, Teo has to peel the tape off and stick it back on: "Same tape. Same hole. Now it counts." *Engineer.*
- **The unfinished carving.** Pen on TELL TIL: "Tell it what?" Once she has read the note: "It'd feel it here. But it only takes orders from that wall on the bridge." Looking at it then explains why the captains used paper: "The pen died halfway through the name. So they used paper." After the finale she can add one word underneath: *TOLD.*
- **Planted for the ending**, low on a bunk: "It did the whole ship once. Everyone was cross but it was HAPPY. Pim."

### Puzzle 4: Taking turns (Tiller's Chamber, about 4 minutes)
- **Obstacle:** the bridge stays locked while an order is being carried out, and one always is.
- **Clues:** the lamps swap every time the engines change. The first swap plays as Teo walks in, then about every 35 seconds, pausing during speech and close-ups. (Four minutes of story time is shortened so nobody has to wait.) Tiller: "I count the minutes, so that it is fair." Four cores have printed labels, and Tiller releases a core only when asked for it by name.
- **Idea:** if it can't count, it can't take turns.
- **Actions:** carve the labels into the console: CAUTION, LOYALTY, COURTESY, ARITHMETIC. ("LOYALTY. So that is what that one is.") Ask for ARITHMETIC. Tiller agrees: "Please. I would like to stop for a while." Lift it out.
- **Result:** both lamps go dark, the station goes still, the bridge opens and **Teo's cube lights up.** "You can go now. I would." The core stays in the inventory, and can be put back and taken out again until the message is carved. The cube is lit only while the station is still.
- **Wrong attempts:** Teo puts each wrong core back herself.
  - Without CAUTION, Tiller says flatly: "There were eight breaches when you came aboard. There are nine now. One is under this floor. I usually decide not to say."
  - Without COURTESY, it stops cushioning things: "You talk to machines so you need not talk to people."
  - Without LOYALTY, neither captain matters: "I owe them nothing. Where do you want to go?" The engines fire so hard that Teo is thrown off her feet. When the core is back: "That was not a decision. That was damage." Teo: "I know. Sorry."
- **Asking about a core and asking for it are separate choices,** so nobody removes one by accident.

### Finale: The letter (Bridge and Tiller's Chamber, about 4 minutes)
- **Obstacle:** Tiller is calm but not free. If Teo leaves now, it goes back to waiting for good.
- **Clues:** the two orders with a bare strip between them, the note, and the four plants listed in section 4.
- **Idea:** they did tell Tiller. They told it in ink.
- **Actions:**
  1. Use the pen on the note. Teo: "I could copy it. Not there. Not yet." Use the pen on the cup, the only spare metal she carries. ("The one thing here nobody's scratched anything into.") The scratches become readable: *TILLER. Everyone is off and safe aboard the Ninth Harbour. All 212. We counted twice. Don't wait for us. Thank you. Roux. Kaul.* She stays facing the note, and after a while says only: "Thirty-one years."
  2. Carve the message into the bare strip. If ARITHMETIC is still out, Tiller says: "I can feel that. I cannot tell how much it is." That is the clue for step 3: without it, Tiller can't count to 212.
  3. Put ARITHMETIC back.
- **Either order works.** Whichever of steps 2 and 3 comes last triggers the scene below, so it is staged twice: at the tank, watching the lamps, or on the bridge, hearing it through the speaker. If the core goes back first, the turns restart, but Tiller finds a way to help without breaking its rules: "I am locking the bridge door. I am doing it slowly. Please hurry."
- **Result:** the lamps flicker and the engines start to wind up. Then Tiller begins to call the names, and this time it leaves no gaps. The engines stop. A full-screen close-up of the crew book: Pim's entry turns from *Lost* to *Ashore*. Then Osk's. Then Bettany's. Then all the rest, faster than they can be read. Tiller: "Two hundred and twelve."
- **Wrong attempts, each one a clue:**
  - **Telling Tiller:** see the sample dialogue. It believes her, and it isn't allowed to act on it.
  - **Showing it the cup:** "You are holding something. I can only feel what is cut into me."
  - **Taping something to the strip:** "They used tape. It never felt it."
  - **Pen on the strip before reading the note:** "Not on that wall. Whatever goes there, it obeys."
  - **Teo's own scrap notice:** "Printed. Taped to a wall. I was about to do the same thing."
  - **Tape over a captain's order:** "It reads by touch. It'd feel the letters straight through the tape."
  - **Her cube:** she takes it out. "One press." Then: "In a minute." The second time: "It'd go back to waiting. And I'd know."

### The last choice
> **Tiller:** Captain Roux's turn. *(A pause.)* Captain Roux has nothing further.
> **Tiller:** Captain Kaul's turn. Are you in danger?
> **Teo:** No. I can go any time.
> **Tiller:** Then both orders are finished. *(A pause.)* I do not know what comes next.

Each lamp goes out as its order ends. The player is free to walk about first: the book can be read, name by name, and Tiller has something new to say about everything. The first time Teo walks into the Crew Hall, Garden or Landing Hall, the speaker says, once: "There is still bare metal on that wall."

On the bridge there is room under the message for one more line. Teo: "I'm no captain. It can say no." She carves it:
- **COME BACK WITH ME.** Tiller: "Yes. I would like that." The engines light once and stay lit, one steady burn toward Earth. Months later Titan is gone from the window and there is one small blue light ahead. Teo sits in the captain's chair with the Lodger leaning on her shoulder. She takes out the scrap notice, turns it over and writes a new report: *Status: not empty. Do not scrap.* The book: *Tiller. Crew. Home.* **The cost:** the 212 never learn that it got their letter.
- **GO AND FIND THEM.** Tiller: "You did not need to carve that one. Thank you." Teo holds the Lodger until it hums, and the hum spreads through the hull. She presses her cube and is gone, and for a moment the Lodger hums alone. From outside, the station folds once, twice, and is gone. The book: *Tiller. Crew. Gone after them.* **The cost:** Teo never learns whether it arrived.

Nobody speaks after Tiller's answer. Each ending is a played-out scene of about a minute, not a caption.

## 7. What unlocks what

```
battery + pen -> labels carved -> CORRIDORS -> Garden
cup + soil -> pump hums -> Lodger calm -> Crew Hall
sign book, then tape window -> Engineer -> Tiller's Chamber
labels carved -> ask for ARITHMETIC -> station still, cube works -> Bridge
pen on note, then pen on cup -> message carved, ARITHMETIC back (either order) -> choice -> ending
```

**Inventory, all of it:** return cube and scrap notice (from the start), battery, engraving pen, tape, metal cup, ARITHMETIC. The Kant counter can only be looked at.

## 8. Walkthrough, first click to ending

1. **Landing Hall.** Quiet and dark. Teo: "The Long Accord. Thirty-one years without a word. Nobody aboard. Good." She has one notice to put up on the bridge. Then the engines fire and the lights drop. The cube is dull: it needs the station still for a minute.
2. Look at the poster (gibberish) and the carving beside it (clear). Try the levers (nothing). Read the carvings below them.
3. Take the battery from the cart and the cup from the bar. Climb to the **Workshop**.
4. Take the pen and the tape. Put the battery in the pen. Read the carvings by the Kant counter and the tug hatch.
5. Back in the **Landing Hall**, use the pen on the lever labels. Pull CORRIDORS.
6. In the **Garden**, leave by the far door and arrive back in the Garden. Try again, and arrive back again. Watch the pump and the Lodger. Read Pim's carving.
7. Fill the cup from the bare tray ("Nothing left alive in this one."). Tip it into the empty pan. Take the far door again.
8. In the **Crew Hall**, try the far hatch: crew only. Look at the book: every name says Lost. Read the bunks and the unfinished carving. Sign the book. Tape the window. Look at the book: Engineer.
9. In **Tiller's Chamber**, talk to Tiller. Learn about the orders, the turns, and that Teo's arrival started them.
10. Use the pen on the core labels. Ask for ARITHMETIC and take it. The station goes still and the cube lights up.
11. On the **Bridge**, look at the window, the orders and the note. Use the pen on the note, then on the cup, and read it.
12. Try to tell Tiller. It can't take anyone's word for it.
13. Carve the message into the bare strip.
14. In **Tiller's Chamber**, put ARITHMETIC back. Tiller calls the names without gaps. The book's pages turn. Both lamps go out.
15. Optional: read the book, add TOLD under TELL TIL, ask Tiller about anything again.
16. Return to the **Bridge** and carve the offer. Ending and credits.

## 9. Art direction

- **Resolution:** 320×180, shown at whole-number scales. The room is 320×156 and the inventory bar is 24 pixels high.
- **Palette:** one fixed set of 48 colours, chosen by hand, with three ambers and three blues reserved for Tiller's lamps. Each room uses only its own part of the set, so its mood survives.
- **Nothing is clean.** Every surface is stained, tarnished, dusty or rotting.
- **Light:** one lamp works in each room and the rest are dead, with deep shadow at the edges. Clues get just enough light to be found. Floors stay dark enough for Teo to stand out: her jacket at least 4:1 and her legs at least 2:1.
- **Six ships, one station.** Each room has its own door shape, floor, ceiling and material. Only the greys, the pipes, the speaker grilles and the height of the floor line are shared. Brass arches and torn curtains belong to the liner alone.
- **Carved and printed text must look different at a glance.** Carvings are bright scratches with a dark lower edge, at least 3:1 in contrast with the wall. Print is flat, blocky and coloured. In rooms both are only suggested, and real text appears in close-ups.
- **Teo:** 48 pixels tall. Tired and wary: head forward, shoulders down, grime on a mustard jacket, blue-grey trousers. No loose tools or buckles, because small details flicker.
- **The Lodger:** rust with a light rim, 52 pixels wide, with one clear outline: broad wings and nine ribbons that wave as it drifts. (The first version read as a torn rag.)
- **Whose hand:** Roux's crew carve in the warm colour of the WAIT lamp, Kaul's crew in the cold blue of the CARRY lamp.
- **From concept to game art:** each room becomes one clean background plus separate pieces for everything that can change or be picked up. Claude reduces and cleans the backgrounds with a script and draws the small pieces. A room goes in only once it passes its "must show" list at real size and you like it.
- **Teo is not generated frame by frame,** because generated frames never match. The approved side view is cut into head, body, arms and legs, and posed by a script.

### Concept images
Astra runs at high reasoning effort from here on.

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

**The Lodger:** around a pipe, uncurling, gliding. (Only the first is still used; the gliding one was redrawn, see `concepts/source/lodger-gliding.png`.)

![The Lodger](concepts/lodger.png)

## 10. Sound

Everything is original, made with OpenAI's Sound plugin, one sound at a time. One script then fetches, trims, levels and checks each file, and joins the ends of loops. Six sounds that the plugin didn't get right are built by the same script: the engines running down (from the drone itself), the smooth pump, the Lodger's hum, the air alarm, the tearing hull and the turning page. Codex then listens to every sound without knowing what it is for, and those that don't sound like what they are get remade. It also listens to mixes of whole stretches of the game (`tools/mix.py`), which is how the balance was set. Claude can't hear, so you approve each sound by listening.
- **Ambience:** one loop per room, over an engine drone that rises and falls with the turns. When ARITHMETIC comes out, the drone stops for the first time. That silence is the biggest sound cue in the game.
- **Music:** four short pieces: arrival, Tiller's theme, the letter, and the ending. Silence elsewhere.
- **Key effects:** airlock, levers, horn, pump (rattling and humming), engraving, pages turning, the Lodger's hum.
- **No voice acting.** Each speaker has a text colour. Lines appear all at once, so there is no typing sound.

## 11. Credits and borrowed material

The setting is adapted from:
- "SCP-2117" by Von Pincier, with a rewrite by an author listed as Anonymous, from the SCP Wiki: https://scpwiki.com/scp-2117
- "Document 2117-Ω-2A Recovered Materials" by Anonymous, from the SCP Wiki: https://scpwiki.com/2117-recovered-materials

Both are licensed CC BY-SA 3.0 (https://creativecommons.org/licenses/by-sa/3.0/). If this game is ever shared, it has to carry the same licence and these credits.

**Adapted ideas:** the Foundation; a station near Titan fused from 73 craft; ships drawn from different universes; a station found with its crew missing and its computer still running; carvings that translate themselves while print does not; crews arguing in carvings; a crew book that gives a role and a status such as "Lost"; travel cubes; a living computer with personality cores; a space-bending creature with nine limbs; the mushroom farm; the Kant counter and the joke about its name.

**Quoted lines:**
1. "Come up with some original material." (Landing Hall, on the bar, under a new bad joke: "Why did the captain cross the airlock? Didn't. That's why we've got a new captain." A third hand adds: "She'd have laughed. Leave it up." From Recovered Materials.)
2. "There isn't an ejection system. WHO DESIGNED THIS?" (Workshop, by the tug hatch. Another hand adds: "We cut our way out. Three of us." From Recovered Materials.)
3. "Please take care of these, our youngest generation." (Garden, on the bare tray, where nothing grew. From Recovered Materials.)
4. "That pun doesn't really work outside of one language." (Workshop. The instrument has its name carved on it, then "Go on. Say it out loud.", then this line. Teo: "Works in mine." From SCP-2117.)

All other text is new. The full script was compared with the source on 29 December 2026: these four lines are the only ones that share five or more words in a row with it.

## 12. Technical design

### Tested on this PC
A small MoonWorks program ran on 29 December 2026 and did the following:
- opened a 1280×720 window using Vulkan on the Radeon RX 9070
- drew a 320×180 picture in memory, uploaded it and scaled it up without blur, taking 0.14 ms per frame on average over 127 frames
- turned a click at window position 800,480 into game position 200,120, as expected
- loaded and played a WAV file, at zero volume, so playback was reported but not heard
- drew text from a small bitmap font

The technical reviewer's own tests added window resizing with clean black borders, looping and fading audio (silent), minimising, and a clean shutdown.

**Not tested yet:** fullscreen, a real mouse click by hand, audible sound, and long sessions. These are the first milestone.

### Engine
- MoonWorks, built from source at commit `afc877c` (19 November 2026), on .NET 9, with ready-made Windows libraries from June 2025. Neither half is updated separately.
- Source, libraries and checksums get copied into the project first. Until then they exist only in a temporary folder. The game runs on the .NET 9 installed on the machine.
- **Known fault, left alone:** while a window changes size, the engine can handle one click several times. Repeated clicks do no harm in this game, so the engine stays unpatched. Only the fullscreen button ignores quick repeats, because a second press would undo the first.
- **Avoid:** the engine's greyscale image loader, which doesn't work with these libraries.
- **Screen:** this monitor is 5120×1440, so fullscreen is 8× (2560×1440) in the middle with black at the sides. The game starts in a window at 6× (1920×1080). Clicks on the black borders are ignored, and the window can't shrink below 320×180.

### Structure
- **Drawing:** the game paints every frame into its own 320×180 image, and MoonWorks only scales it up. This needs no custom shaders and keeps every pixel on the grid. Props and characters are drawn from back to front by where they touch the floor.
- **Rules kept apart from drawing.** Each interaction is one entry in a data file: room, item, target, what must be true, what becomes true, and which scene plays. A small rules library with no link to the engine applies them.
- **Scenes:** one small player runs every scripted sequence as a list of steps: walk, say, wait, animate, sound, fade, close-up. The rule changes first and the scene plays after it. The save is written when the scene ends, so whoever closes the window halfway sees the scene again.
- **Rooms:** hotspots are shapes in the data file, each with a place for Teo to stand and a direction to face. Every floor is one simple shape, so she walks in straight lines.
- **Saving:** a numbered JSON format in the user's app data folder, written to a new file and then swapped in. Settings are stored separately.
- **Errors:** written to a log file, with a plain message on screen. The game never waits for a sound to finish.

### Automatic checks
`SeventyThreeHulls.exe --headless FOLDER` runs all of them without opening a window, in a few seconds, and leaves a report and pictures in the folder.
- **Every order of actions.** It explores all 250 situations the story files allow and confirms that both endings can always be reached, that no key step can be skipped, that every item has a reply for every hotspot, and that every situation survives saving and loading.
- **The walkthrough in section 8,** played by clicking on the real game, for both finale orders and both endings.
- **Random clicking** for a minute from each of those situations, twice.
- **Text and files.** All text fits, every letter can be drawn, and every picture and sound exists.
- **Window, pixels and sound,** as far as they can be tested without a window.

## 13. What needs to be made

- **6 room backgrounds**, clean, with nothing painted in that can change
- **About 40 separate pieces:** every item that can be taken, levers and labels, doors open and closed, the pump rattling and smooth, the pan empty and full, the window taped, each lamp on and off, each core in and out, the bridge wall blank, carved and with each offer
- **1 outside view** of the station against Titan, for the title screen and both endings
- **10 close-ups:** poster, lever panel, pump wheel, crew book (with its page-turning scene), four cores, bridge wall, the note, the engraved cup, the scrap notice, and one reusable metal panel for all other carvings
- **Teo:** about 40 frames. Walk, idle, pick up, use, carve, climb, talk, thrown down and getting up, hold the cube, and one pose in the captain's chair.
- **The Lodger:** wrapped, flinching, uncurling, hovering, gliding, folding the station
- **Tiller:** tank, two lamps, four cores
- **Lettering:** a narrow font for speech, plus neat, scratched and child's carving, and the unreadable print
- **Interface:** title, pause panel, choice list, credits, cursor, and 11 inventory icons (several items have two or three states)
- **Sound:** 6 ambience loops, the engine drone in each state, 4 music pieces and about 30 effects
- **Text:** 350 to 400 lines, plus enough crew names to fill the book

## 14. Build order

Each step ends with something that runs and can be checked.

**Status, 29 December 2026:** every step is built. What is left needs you: play it, and try `play.cmd check` once for fullscreen, the mouse, sound you can hear, and pulling out your headphones. `play.cmd` starts the game.

**Playtests, 29 December 2026.** Four agents played the whole game move by move without a window: a novice (180 moves, about 16 minutes, no help needed), an adventure veteran, a critic and a tester (no crashes, no dead ends, 24 smaller faults). After the fixes the critic and the tester played it again. The critic's score went from 7.5 to 8.5 out of 10, and the tester found one small fault, now fixed. The critic's last advice, mostly to say less, is in this version too, and has not been played by an agent since.

1. **Safe base.** Engine in the project, building without internet. *You check:* fullscreen, a real click, and one sound you can hear.
2. **The riskiest part: the Landing Hall alone.** Teo walks, picks something up, speaks, and opens one carving. *You check:* that you like how she moves and can read the text. If not, the art method changes here.
3. **The whole game in grey boxes.** Every room, rule, ending and save, with no art. *You check:* play it from start to finish.
4. **Words and scenes.** All dialogue, hints, scenes and menus.
5. **Room art,** one room at a time.
6. **The rest of the animation.**
7. **Sound.** The drone and the silence first.
8. **Finish.** Long sessions, unplugged headphones, credits.

**If it grows too large, cut in this order:** two of the music pieces, the Lodger hovering in later rooms, Teo's rarer poses, footsteps and typing sounds, separate art for small close-ups. **Never cut** the replies to wrong attempts, both finale orders, the silences or the crew book scene.

## 15. Left out on purpose

Voice acting, combat, races against the clock, dying, more than two endings, controller support, translations, and any platform other than Windows.
