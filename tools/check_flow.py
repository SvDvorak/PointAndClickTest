"""Check the puzzle design in docs/GDD.md for dead ends.

Models every action the player can take, explores every reachable situation, and
confirms that an ending can still be reached from each one.

Usage: python tools/check_flow.py
"""
from collections import deque

ROOMS = {"landing", "workshop", "garden", "crew", "chamber", "bridge"}
# Facts that can become true. "room" is tracked separately.
START = ("landing", frozenset())


def actions(state):
    """Yield (name, new_state) for everything the player can do."""
    room, f = state
    has = f.__contains__

    def go(name, to):
        return name, (to, f)

    def do(name, add=(), drop=()):
        return name, (room, (f | set(add)) - set(drop))

    if room == "landing":
        yield go("climb to workshop", "workshop")
        if not has("battery") and not has("pen_on"):
            yield do("take battery", ["battery"])
        if not has("cup"):
            yield do("take cup", ["cup"])
        if has("pen_on") and not has("levers_carved"):
            yield do("carve lever labels", ["levers_carved"])
        if has("levers_carved") and not has("corridors"):
            yield do("pull CORRIDORS", ["corridors"])
        if has("corridors"):
            yield go("enter garden", "garden")
    if room == "workshop":
        yield go("climb down", "landing")
        if not has("pen"):
            yield do("take pen", ["pen"])
        if not has("tape"):
            yield do("take tape", ["tape"])
    if has("pen") and has("battery"):
        yield do("put battery in pen", ["pen_on"], ["battery"])
    if room == "garden":
        yield go("near door", "landing")
        yield go("far door", "crew" if has("calm") else "garden")
        if has("cup") and not has("soil") and not has("calm"):
            yield do("fill cup", ["soil"])
        if has("soil"):
            yield do("tip soil into pan", ["calm"], ["soil"])
    if room == "crew":
        yield go("back to garden", "garden")
        if not has("signed"):
            yield do("sign book", ["signed"])
        if has("tape"):
            # Taping after signing always counts, even if it was taped before.
            yield do("tape window", ["taped"] + (["engineer"] if has("signed") else []))
        if has("engineer"):
            yield go("far hatch", "chamber")
    if room == "chamber":
        yield go("back to crew hall", "crew")
        if has("pen_on") and not has("cores_carved"):
            yield do("carve core labels", ["cores_carved"])
        if has("cores_carved") and not has("core_out") and not has("bridge_open"):
            yield do("ask for ARITHMETIC", ["core_out", "bridge_open"])
        if has("core_out"):
            yield do("put ARITHMETIC back", [], ["core_out"])
        elif has("bridge_open") and not has("message"):
            yield do("ask for ARITHMETIC again", ["core_out"])
        if has("bridge_open"):
            yield go("enter bridge", "bridge")
    if room == "bridge":
        yield go("back to chamber", "chamber")
        if has("pen_on") and has("cup") and not has("note_read"):
            yield do("copy note onto cup", ["note_read"])
        if has("note_read") and not has("message"):
            yield do("carve message", ["message"])
        if has("message") and not has("core_out"):
            yield "carve offer", ("ENDING", f)


def explore():
    seen, back, queue = {START}, {}, deque([START])
    dist = {START: 0}
    first_end = None
    while queue:
        s = queue.popleft()
        if s[0] == "ENDING":
            first_end = first_end or s
            continue
        for name, n in actions(s):
            back.setdefault(n, []).append((s, name))
            if n not in seen:
                seen.add(n)
                dist[n] = dist[s] + 1
                queue.append(n)
    return seen, back, dist, first_end


seen, back, dist, end = explore()
good, queue = set(), deque(s for s in seen if s[0] == "ENDING")
good.update(queue)
while queue:
    for prev, _ in back.get(queue.popleft(), []):
        if prev not in good:
            good.add(prev)
            queue.append(prev)

stuck = seen - good
unseen = ROOMS - {s[0] for s in seen}
print(f"situations checked: {len(seen)}")
print(f"dead ends: {len(stuck)}")
print(f"rooms never reached: {sorted(unseen) or 'none'}")
print(f"fewest actions to an ending: {dist[end] if end else 'no ending found'}")
for room, facts in sorted(stuck, key=lambda s: len(s[1]))[:5]:
    print("  stuck in", room, "with", sorted(facts))

# Each of these must be impossible to skip: remove it and no ending may remain.
if end:
    for need in ["levers_carved", "calm", "signed", "engineer", "cores_carved", "note_read", "message"]:
        q, ok, vis = deque([START]), False, {START}
        while q:
            s = q.popleft()
            if s[0] == "ENDING":
                ok = True
                break
            for _, n in actions(s):
                if n not in vis and need not in n[1]:
                    vis.add(n)
                    q.append(n)
        print(f"can skip '{need}': {'YES, PROBLEM' if ok else 'no'}")
raise SystemExit(1 if stuck or unseen or not end else 0)
