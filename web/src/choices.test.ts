import { beforeEach, describe, expect, it } from "vitest";
import { DEFAULT_CHOICES, loadChoices, loadRecent, rememberSet, saveChoices, toGame, withGame } from "./choices";
import type { Game } from "./game";

beforeEach(() => localStorage.clear());

describe("toGame", () => {
  it("always includes the core set, in the order the sets came out", () =>
    expect(toGame({ ...DEFAULT_CHOICES, side: "blue", sets: ["americas", "european"] })).toEqual({
      mode: "standard",
      side: "blue",
      sets: ["core", "european", "americas"],
      modules: [],
    }));

  it("adds Asia and drops the side for a duet game", () =>
    expect(toGame({ ...DEFAULT_CHOICES, mode: "duet", side: "green" })).toMatchObject({ side: null, sets: ["core", "asia"] }));

  it("ignores hummingbirds without the Americas set", () => {
    const choices = { ...DEFAULT_CHOICES, hummingbirds: true };
    expect(toGame(choices).modules).toEqual([]);
    expect(toGame({ ...choices, sets: ["americas"] }).modules).toEqual(["hummingbirds"]);
  });
});

describe("withGame", () => {
  const mine = { ...DEFAULT_CHOICES, sets: ["european"], hummingbirds: true, avoidRecent: false };

  it.each<Game>([
    { mode: "standard", side: "blue", sets: ["core", "americas"], modules: ["hummingbirds"] },
    { mode: "standard", side: "green", sets: ["core", "americas"], modules: [] },
    { mode: "duet", side: null, sets: ["core", "oceania", "asia"], modules: [] },
  ])("describes the game, and keeps the other choices: %o", (game) => {
    const choices = withGame(mine, game);
    expect(toGame(choices)).toEqual(game);
    expect(choices.avoidRecent).toBe(false);
  });

  it("doesn't leave Asia ticked when a duet game becomes a standard one", () => {
    const duet = withGame(mine, { mode: "duet", side: null, sets: ["core", "asia"], modules: [] });
    expect(toGame({ ...duet, mode: "standard" }).sets).toEqual(["core"]);
  });
});

describe("saved choices", () => {
  it("come back, except for the board side", () => {
    saveChoices({ ...DEFAULT_CHOICES, side: "green", sets: ["oceania"], avoidRecent: false });
    expect(loadChoices()).toEqual({ ...DEFAULT_CHOICES, side: null, sets: ["oceania"], avoidRecent: false });
  });

  it("survive bad data", () => {
    localStorage.setItem("choices", "{nope");
    expect(loadChoices()).toEqual(DEFAULT_CHOICES);

    localStorage.setItem("choices", JSON.stringify({ sets: ["nope", 3], sources: ["x"], duetGoals: 9, mode: "solo" }));
    expect(loadChoices()).toEqual(DEFAULT_CHOICES);
  });
});

describe("recent goals", () => {
  it("keeps the last five sets, newest first", () => {
    for (const id of ["a", "b", "c", "d", "e", "f"]) rememberSet([id]);
    expect(loadRecent()).toEqual([["f"], ["e"], ["d"], ["c"], ["b"]]);
  });

  it("replaces the set a swap changed, and doesn't repeat one", () => {
    rememberSet(["a", "b"]);
    rememberSet(["a", "c"], ["a", "b"]);
    rememberSet(["a", "c"]);
    expect(loadRecent()).toEqual([["a", "c"]]);
  });
});
