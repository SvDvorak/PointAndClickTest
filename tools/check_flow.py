"""Check the puzzle rules in docs/GDD.md for dead ends.

Models every action that changes what is true in the game, explores every reachable
situation, and confirms that BOTH endings can still be reached from each one.
Actions that only give a reply (VENT, HORN, the pump switch, wrong cores) are left out.
An item can be picked up only once, so a rule that loses one shows up as a dead end.

Usage: python tools/check_flow.py
"""
from collections import deque

ROOMS = {"landing", "workshop", "garden", "crew", "chamber", "bridge"}
ENDINGS = ("COME BACK WITH ME", "GO AND FIND THEM")
STEPS = ["levers_carved", "calm", "signed", "engineer", "cores_carved", "note_read", "message", "done"]
START = ("landing", frozenset())


def actions(state):
    """Yield (name, new_state) for everything that changes the situation."""
    room, f = state
    has = f.__contains__

    def go(name, to):
        return name, (to, f)

    def do(name, add=(), drop=()):
        new = (f | set(add)) - set(drop)
        # The letter scene plays as soon as the message is carved and ARITHMETIC is in.
        if "message" in new and "core_out" not in new:
            new |= {"done"}
        return name, (room, frozenset(new))

    def take(item):
        return do(f"take {item}", [item, f"took_{item}"])

    if room == "landing":
        yield go("climb to workshop", "workshop")
        if not has("took_battery"):
            yield take("battery")
        if not has("took_cup"):
            yield take("cup")
        if has("pen") and has("pen_on") and not has("levers_carved"):
            yield do("carve lever labels", ["levers_carved"])
        if has("levers_carved") and not has("corridors"):
            yield do("pull CORRIDORS", ["corridors"])
        if has("corridors"):
            yield go("enter garden", "garden")
    if room == "workshop":
        yield go("climb down", "landing")
        if not has("took_pen"):
            yield take("pen")
        if not has("took_tape"):
            yield take("tape")
    if has("pen") and has("battery"):
        yield do("put battery in pen", ["pen_on"], ["battery"])
    if room == "garden":
        yield go("near door", "landing")
        yield go("far door", "crew" if has("calm") else "garden")
        if has("cup") and not has("soil") and not has("calm"):
            yield do("fill cup", ["soil"])
        if has("cup") and has("soil"):
            yield do("tip soil into pan", ["calm"], ["soil"])
    if room == "crew":
        yield go("back to garden", "garden")
        if not has("signed"):
            yield do("sign book", ["signed"])
        if has("tape") and not has("engineer"):
            # Tape put up before signing does not count, but it can be peeled off and reused.
            yield do("tape window", ["taped"] + (["engineer"] if has("signed") else []))
        if has("engineer"):
            yield go("far hatch", "chamber")
        if has("done") and has("pen_on") and not has("told"):
            yield do("add TOLD", ["told"])
    if room == "chamber":
        yield go("back to crew hall", "crew")
        if has("pen") and has("pen_on") and not has("cores_carved"):
            yield do("carve core labels", ["cores_carved"])
        if has("cores_carved") and not has("core_out") and not has("message"):
            yield do("ask for ARITHMETIC", ["core_out", "bridge_open"])
        if has("core_out"):
            yield do("put ARITHMETIC back", [], ["core_out"])
        if has("bridge_open"):
            yield go("enter bridge", "bridge")
    if room == "bridge":
        yield go("back to chamber", "chamber")
        if has("pen") and has("pen_on") and has("cup") and not has("note_read"):
            yield do("copy note onto cup", ["note_read"])
        if has("pen") and has("note_read") and not has("message"):
            yield do("carve message", ["message"])
        if has("pen") and has("done"):
            for ending in ENDINGS:
                yield f"carve {ending}", (ending, f)


def explore(without=None):
    """Every reachable situation, how it was reached, and the fewest actions to it."""
    back, dist, queue = {}, {START: 0}, deque([START])
    while queue:
        s = queue.popleft()
        if s[0] in ENDINGS:
            continue
        for _, n in actions(s):
            if without and without in n[1]:
                continue
            back.setdefault(n, []).append(s)
            if n not in dist:
                dist[n] = dist[s] + 1
                queue.append(n)
    return back, dist


def can_reach(ending, back, dist):
    good = {s for s in dist if s[0] == ending}
    queue = deque(good)
    while queue:
        for prev in back.get(queue.popleft(), []):
            if prev not in good:
                good.add(prev)
                queue.append(prev)
    return good


def main():
    back, dist = explore()
    playing = {s for s in dist if s[0] not in ENDINGS}
    problems = 0
    print("situations checked:", len(playing))
    for ending in ENDINGS:
        stuck = playing - can_reach(ending, back, dist)
        fewest = min((d for s, d in dist.items() if s[0] == ending), default="none")
        print(f"{ending}: {len(stuck)} dead ends, fewest actions {fewest}")
        for room, facts in sorted(stuck, key=lambda s: len(s[1]))[:3]:
            print("  stuck in", room, "with", sorted(facts))
        problems += len(stuck) + (fewest == "none")
    unseen = ROOMS - {s[0] for s in dist}
    print("rooms never reached:", sorted(unseen) or "none")
    for step in STEPS:
        if any(s[0] in ENDINGS for s in explore(without=step)[1]):
            print(f"PROBLEM: the ending can be reached without '{step}'")
            problems += 1
    print("steps that cannot be skipped:", ", ".join(STEPS) if not problems else "see above")
    return 1 if problems or unseen else 0


if __name__ == "__main__":
    raise SystemExit(main())
