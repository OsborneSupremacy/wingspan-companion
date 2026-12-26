import { describe, expect, it, test } from "vitest";
import { type Game, isPlayable, readLink, writeLink } from "./game";
import { testGoal } from "./testGoals";

// The same cases as GoalSetLinkTests.cs: the browser writes these links and the API reads them.
describe("share links", () => {
  const goalIds = ["a", "b", "c", "d"];

  it("writes a standard game as the spec shows", () =>
    expect(writeLink({ goalIds, mode: "standard", side: "green", sets: ["core", "european"], modules: [] })).toBe(
      "r1=a&r2=b&r3=c&r4=d&side=green&sets=core,european",
    ));

  it("writes the mode and no side for a duet game", () =>
    expect(writeLink({ goalIds, mode: "duet", side: null, sets: ["asia"], modules: [] })).toBe(
      "r1=a&r2=b&r3=c&r4=d&mode=duet&sets=asia",
    ));

  test.each([
    "r1=a&r2=b&r3=c&r4=d&side=blue",
    "r1=a&r2=b&r3=c&r4=d&side=green&sets=core,americas&modules=hummingbirds",
    "r1=a&r2=b&r3=c&r4=d&mode=duet&sets=asia",
    "r1=a%26b&r2=b&r3=c&r4=d&side=green",
  ])("round trips %s", (query) => expect(writeLink(readLink(`?${query}`)!)).toBe(query));

  it("accepts encoded commas", () =>
    expect(readLink("r1=a&r2=b&r3=c&r4=d&side=green&sets=core%2Casia")?.sets).toEqual(["core", "asia"]));

  test.each([
    "",
    "r1=a&r2=b&r3=c&side=green",
    "r1=a&r2=b&r3=c&r4=&side=green",
    "r1=a&r2=b&r3=c&r4=d",
    "r1=a&r2=b&r3=c&r4=d&side=red",
    "r1=a&r2=b&r3=c&r4=d&mode=solo&side=green",
    "r1=a&r2=b&r3=c&r4=d&mode=duet&side=green",
    "r1=a&r2=b&r3=c&r4=d&side=green&sets=nope",
    "r1=a&r2=b&r3=c&r4=d&side=green&modules=nope",
  ])("rejects %s", (query) => expect(readLink(query)).toBeNull());
});

describe("isPlayable", () => {
  const green: Game = { mode: "standard", side: "green", sets: ["core"], modules: [] };
  const blue: Game = { ...green, side: "blue" };
  const duet: Game = { mode: "duet", side: null, sets: ["core", "asia"], modules: [] };

  it("needs the board side", () => {
    const goal = testGoal("a", { scoringSides: ["green"] });
    expect([green, blue, duet].map((game) => isPlayable(goal, game))).toEqual([true, false, true]);
  });

  it("keeps blue-only goals out of duet games", () =>
    expect(isPlayable(testGoal("a", { scoringSides: ["blue"] }), duet)).toBe(false));

  it("only uses duet goals in duet games", () => {
    const goal = testGoal("a", { modes: ["duet"], scoringSides: [], requiresSets: ["asia"] });
    expect([green, duet].map((game) => isPlayable(goal, game))).toEqual([false, true]);
  });

  it("needs the set and the module", () => {
    const goal = testGoal("a", { requiresSets: ["americas"], requiresModules: ["hummingbirds"] });
    const americas = { ...green, sets: ["core", "americas"] };
    expect([green, americas, { ...americas, modules: ["hummingbirds"] }].map((game) => isPlayable(goal, game))).toEqual([
      false,
      false,
      true,
    ]);
  });
});
