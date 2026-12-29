# Critiques and what changed

There have been two rounds of review, each listed here in full with what was done about it.
- **Round one** (version 0.1 to 0.2): a game designer, a writer and a pixel artist. None saw the others' notes or my opinions.
- **Round two** (version 0.2 to 0.3): a first-time player, a tone editor and a technical reviewer. Some round one fixes were changed again here.

# Round two

## First-time player
Played a text version without seeing this document, and finished it in 137 commands with no hints (checked against the log). It wasn't perfectly blind: background notes passed along at launch named SCP-2117 and mentioned a discussion about tone.

1. **Tiller repeats things it now knows are wrong after the climax.** Fixed. Every topic and close-up has a new version once the story passes it.
2. **Nothing leads back to the bridge.** Fixed. A speaker says: "There is still bare metal on that wall."
3. **The ending is over in three lines.** Fixed. Each ending is a played-out scene of about a minute.
4. **The Lodger moving the whole station came from nowhere.** Fixed. Pim's second carving plants it, and the Lodger appears in every later room.
5. **Wanted to finish "TELL TIL".** Added. After the finale she can carve *TOLD* under it.
6. **"The engines stop" when they had already stopped.** Fixed. They start to wind up first.
7. **The game chose the cup for the player.** Fixed. The player now has to think of it.
8. **Asking about a core removed it.** Fixed. Asking about one and asking for one are separate.
9. **The LOYALTY scene was unclear.** Rewritten.
10. **The shaking became wallpaper and never felt dangerous.** Fixed. It is shown and heard, never announced, and gets worse.
11. **The crew book couldn't be reread.** Fixed.
12. **Flat replies** (battery on the door, pen on the scrap notice, benches, bar, soil). Fixed.

**Untested:** the hints, the second ending and leaving early.

## Tone editor
Judged against: dark and lonely, with humour only as people coping.

1. **Twenty lines broke the tone,** mostly Tiller sounding witty and the first carvings being plain jokes. All replaced.
2. **Three missing lines:** Teo's first look at the book, Tiller's answer to the offer, and the early speaker hints. All added.
3. **The mood lurched in the first four rooms.** Fixed. Section 5 now has a mood for each room and a limit on jokes.
4. **Too little menace early on.** Fixed. There is half a minute of quiet, then a speaker calling names to nobody.
5. **Too little quiet at the end.** Fixed. There is no music after the lamps go out, and nobody speaks after Tiller's answer.
6. **The palette had no dull warm grey or olive, so grime turned orange.** Fixed. Seven duller colours went in and seven brighter ones came out. Each room also uses only its own part of the palette now.
7. **All eight pictures** were too clean, bright or friendly in places. All redrawn.
8. **The action line looked cheerful.** Its colour is fixed. The narrow font gets made in build step 2.
9. **The document never said what the jokes were for.** Fixed on page one.

## Technical reviewer
1. **The engine isn't in the project (blocker).** It is now the first build step. I haven't copied it in yet, because building waits for your approval.
2. **One click can count several times while the window resizes.** Not patched, by your decision: it is unlikely in play and repeated clicks do no harm. The fullscreen button ignores quick repeats.
3. **Fullscreen would be stretched on this wide monitor.** Specified: 8×, centred, black at the sides.
4. **No plan for scenes, choices, speech, depth or close-ups.** Added to sections 4 and 12.
5. **No title screen, menu or settings.** Added.
6. **Puzzle 4's lamp clue might never be seen.** Fixed. The lamps swap as Teo walks in, then about every 25 seconds.
7. **Rooms were single pictures, but they change.** Section 13 now lists the separate pieces.
8. **Teo's animation is the riskiest art.** She will be posed from cut-out parts, and tested in build step 2.
9. **Nobody was assigned the clean-up of the art.** Now stated in section 9.
10. **One mask image per room isn't enough.** Replaced with shapes in the data files.
11. **Saving was underspecified.** Now covers a spare copy, a version number and interrupted scenes.
12. **The sound steps weren't repeatable.** One script will do it, and you approve by listening.
13. **The document contradicted itself in four places.** All four decided.
14. **Errors and lost sound devices.** Handling added.
15. **300 lines of text was too low.** Now 350 to 400.

**The dead-end checker** claimed more than it proved. It could make a lost item reappear, and it treated both endings as one. It has been rebuilt, and it caught all six mistakes I planted.

**Where I went another way:**
- The reviewer would cut the Lodger from later rooms first. The first-time player needed it there, so it stays as a simple hover and is cut second.
- The reviewer would drop Teo's sitting pose. One is kept for the captain's chair in an ending.
- The third hint level stays, because it is only text.

## Still to fix in the art
- The Lodger's nine limbs can't be counted at game size.
- The Crew Hall lamp's cone has a greenish edge.
- Teo's legs are only just clear of the floors (2.0 to 2.4 to 1).
- Items that can be picked up are painted into these pictures and need to become separate pieces.

# Round one

What version 0.2 did about each finding.

**Where two critics disagreed:** the designer wanted Teo's return cube to stay blocked until the end. The writer wanted it to start working halfway, so that she stays by choice. I followed the writer, because it gives the finale its weight.

## Game designer
1. **Dead end if both leaks are fixed before signing.** Fixed, using the writer's simpler idea: there is one leak, and Teo peels the tape off and sticks it back on.
2. **Teo could leave halfway through.** Now intended. The cube lights up, and she answers "In a minute."
3. **Puzzle 1 solved by pulling every lever.** Fixed. Levers do nothing until their labels are carved.
4. **No answer to telling Tiller, showing it a carving, or taping the message up.** Fixed. Each has a reply that is also a clue.
5. **The last choice broke the story's logic and had no location.** Fixed. Neither order applies any more, and the choice is carved on the bridge.
6. **Nothing showed that Tiller can't read print.** Fixed. It is planted four times (section 4).
7. **Puzzle 4 could be brute-forced.** Fixed. Cores must be asked for by name.
8. **The Garden might trap the player, and sensible ideas got no reply.** Fixed. The near door always works, and the pump switch and bare hands have answers.
9. **The Garden picture showed metal weights, not soil.** Redone.
10. **Pictures lacked what the puzzles need.** Redone, with a "must show" list for each room. One item is still missing (see below).
11. **Tiller can't give honest hints in the finale.** Fixed. It asks questions instead.
12. **The finale's order was muddled.** Fixed. Both orders work and lead to the same close-up of the book.
13. **Uneven difficulty.** Partly changed. The metal tags are gone, which shortens Puzzle 1. The tape can still be picked up early, because the sign-first rule is the real puzzle.
14. **Loose items and silent failures.** Fixed. The Kant counter can only be looked at, and every item has replies.

## Writer
1. **Teo could just say it out loud.** Now the heart of the finale: Tiller believes her but isn't allowed to act on it.
2. **The evacuation didn't hold up.** Rewritten. The power failure knocked Tiller out, and a stranger wrote the note.
3. **Teo could leave when the station went still.** Now intended.
4. **The last choice was hollow.** Rewritten as an offer instead of an order, and each ending has a cost.
5. **The key clue was never planted.** Fixed, using "What do what say?"
6. **The payoff was off screen and about strangers.** Fixed. There is a full-screen close-up, and three named carvers whose entries change first.
7. **The hint voice broke the finale.** Fixed, as above.
8. **Players couldn't follow why Tiller lurches, and the mechanism was too close to "Runaround".** Replaced. The captains now take turns.
9. **Teo had no stake.** Fixed. She came to condemn the station, with a printed notice of her own.
10. **Weak lines.** Replaced, and new samples added for swearing and for the two crews.
11. **The crude pun wasn't written.** Now written out in section 11.
12. **Names blurred together.** The orders are now WAIT and CARRY.
13. **The air shortage and second leak felt arbitrary.** Both removed.
14. **Nobody mentioned leaving the Lodger behind.** Fixed with one line from Tiller.

**On originality:** the writer found no copied wording beyond the four credited lines. Six borrowed ideas were missing from the credits and have been added.

## Pixel artist
1. **No Workshop picture.** Made.
2. **The palette erased the blue lamp.** Fixed. The palette is now a fixed set, with colours reserved for the two lamps.
3. **The Garden contradicted Puzzle 2.** Redone.
4. **Missing doors.** Added in the Crew Hall, Tiller's Chamber and Bridge.
5. **The Landing Hall lacked its clues.** Added.
6. **Carvings and print looked alike.** Improved in every room. The suggested reference sheet will be made at the start of final art.
7. **No close-up screens planned.** Six added to section 13.
8. **The rooms looked like one ship.** Redone, each with its own doors, floor and materials.
9. **The Bridge needed a new picture.** Redone.
10. **The Lodger didn't match its description.** Redone twice. The first attempt was too thin to read as a creature.
11. **Teo got lost against the floors.** Her trousers are lighter and two floors are dimmer. Her jacket now measures at least 4:1 against every lit floor. Her legs measure 2.0 to 3.2.
12. **Teo wasn't ready to animate.** Simplified. The walking test is the first job in final art.
13. **The reduction added noise.** The new images use flatter colours. Stray single pixels, measured the same way before and after: landing hall 10% to 4%, garden 14% to 6%, crew hall 13% to 2%, chamber 11% to 3%, bridge 5% to 3%. Final art will be repainted by hand.
14. **The action line overflowed.** Moved above the inventory bar, across the full width.

The red crosses in Tiller's Chamber were also removed, because that emblem is protected.
