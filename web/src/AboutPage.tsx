import { Link } from "./navigation";

export function AboutPage() {
  return (
    <div className="page prose">
      <h1>About</h1>
      <p>
        Wingspan Companion picks four end-of-round goals for a game of <em>Wingspan</em> and prints them as 1-inch cards, the same
        size as the official tiles. It’s free and has no ads or accounts.
      </p>

      <h2>How it picks goals</h2>
      <p>
        Only goals that work with your sets and your side of the goal board are used. No two goals in a set measure the same kind of
        thing, so you won’t get two egg goals or two habitat goals. When you mix official and fan-made goals, it tries to include both.
      </p>
      <p>Swapping a goal keeps the other three and finds one that fits with them. Locked goals stay put when you regenerate.</p>

      <h2>Printing</h2>
      <p>
        Print on US Letter paper at 100% (“actual size”), then cut along the corner marks. The notes beside the cards explain how each
        goal scores. A ✦ on a card means the goal has a friendlier variant.
      </p>

      <h2>What it remembers</h2>
      <p>
        Your sets, options and last few goal sets are saved in this browser only. A shared link holds the whole goal set, so nothing
        is stored on the server.
      </p>

      <h2>Credits</h2>
      <p>
        Many of the fan-made goals are from CH’s fan-made end-of-round goal tiles, v3.0. “Odd duck” and “Birds of a letter” are from a
        fan-made card whose creator we don’t know. The explanations are in our own words, and the icons were drawn for this site.
      </p>
      <p>
        See every goal in <Link href="/goals">the catalog</Link>, or read the{" "}
        <a href="https://github.com/OsborneSupremacy/wingspan-companion">source code</a>. Made by{" "}
        <a href="https://ahzborn.com">Ahzborn Architects</a>.
      </p>
    </div>
  );
}
