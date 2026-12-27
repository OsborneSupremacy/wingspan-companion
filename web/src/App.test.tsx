import { cleanup, render, screen, waitFor, within } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { afterEach, beforeEach, expect, it, vi } from "vitest";
import { App } from "./App";
import { testGoal } from "./testGoals";

const goals = ["a", "b", "c", "d", "e", "f", "g", "h"].map((id) => testGoal(id));
const SET = "/game?r1=a&r2=b&r3=c&r4=d&side=green&sets=core";

/** What the fake API returns for the next generate request. */
let next: string[] | { error: string };
let requests: URLSearchParams[];

beforeEach(() => {
  localStorage.clear();
  window.history.replaceState(null, "", "/");
  window.scrollTo = vi.fn();
  requests = [];
  next = ["a", "b", "c", "d"];

  vi.stubGlobal("fetch", async (url: string) => {
    if (url === "/api/goals") return Response.json({ goals });
    requests.push(new URL(url, "http://localhost").searchParams);
    return Array.isArray(next)
      ? Response.json({ goals: next.map((id) => goals.find((goal) => goal.id === id)), seed: 1 })
      : Response.json(next, { status: 400 });
  });
});

afterEach(cleanup);

async function open(url = "/") {
  window.history.replaceState(null, "", url);
  render(<App />);
  await screen.findByRole("button", { name: "Generate goals" });
  return userEvent.setup();
}

const click = (user: ReturnType<typeof userEvent.setup>, name: string) => user.click(screen.getByRole("button", { name }));
const titles = () => within(screen.getByRole("list")).getAllByRole("heading").map((heading) => heading.textContent);

it("asks for the board side, then generates a set and puts it in the address", async () => {
  const user = await open();

  await click(user, "Generate goals");
  expect(screen.getByRole("alert").textContent).toMatch(/which side/);
  expect(requests).toHaveLength(0);

  await user.click(screen.getByRole("radio", { name: "Green" }));
  await user.click(screen.getByRole("checkbox", { name: "European Expansion" }));
  await click(user, "Generate goals");

  await waitFor(() => expect(titles()).toEqual(["Goal a", "Goal b", "Goal c", "Goal d"]));
  expect(Object.fromEntries(requests[0]!)).toEqual({
    mode: "standard",
    side: "green",
    sets: "core,european",
    sources: "official,fan,generated",
  });
  const query = "r1=a&r2=b&r3=c&r4=d&side=green&sets=core,european";
  expect(window.location.search).toBe(`?${query}`);
  expect(screen.getByRole("link", { name: "Print PDF" }).getAttribute("href")).toBe(`/api/goal-sets/pdf?${query}`);
});

it("swaps one goal, keeps the others, and doesn't bring back what was swapped out", async () => {
  const user = await open(SET);

  next = ["a", "e", "c", "d"];
  await click(user, "Swap round 2");
  await screen.findByText("Round 2 is now Goal e.");
  expect(requests[0]!.get("locked")).toBe("1:a,3:c,4:d");
  expect(requests[0]!.get("exclude")).toBe("b");

  next = ["a", "f", "c", "d"];
  await click(user, "Swap round 2");
  await screen.findByText("Round 2 is now Goal f.");
  expect(requests[1]!.get("exclude")!.split(",").slice(0, 2)).toEqual(["e", "b"]);
});

it("swaps for the game the link describes, not the one in the form", async () => {
  const user = await open(SET);

  await user.click(screen.getByRole("radio", { name: "Blue" }));
  expect(screen.getByText(/made for a different game/)).toBeTruthy();
  next = ["e", "b", "c", "d"];
  await click(user, "Swap round 1");

  await screen.findByText("Round 1 is now Goal e.");
  expect(requests[0]!.get("side")).toBe("green");
});

it.each([
  ["side=green&sets=core,americas&modules=hummingbirds", { mode: "standard", side: "green", sets: "core,americas", modules: "hummingbirds" }],
  ["mode=duet&sets=core,asia", { mode: "duet", sets: "core,asia" }],
])("regenerates for the link's game: %s", async (game, expected) => {
  const saved = JSON.stringify({ mode: "standard", sets: ["european"], avoidRecent: false });
  localStorage.setItem("choices", saved);
  const user = await open(`/game?r1=a&r2=b&r3=c&r4=d&${game}`);
  expect(screen.queryByText(/made for a different game/)).toBeNull();

  next = ["e", "f", "g", "h"];
  await click(user, "Regenerate all");

  await waitFor(() => expect(titles()).toEqual(["Goal e", "Goal f", "Goal g", "Goal h"]));
  expect(Object.fromEntries(requests[0]!)).toMatchObject(expected);
  expect(localStorage.getItem("choices")).toBe(saved);
});

it("saves the choices once the visitor changes one", async () => {
  const user = await open(SET);
  expect(localStorage.getItem("choices")).toBeNull();

  await user.click(screen.getByRole("checkbox", { name: "Oceania Expansion" }));
  expect(JSON.parse(localStorage.getItem("choices")!)).toMatchObject({ sets: ["oceania"] });
});

it("keeps locked goals when regenerating", async () => {
  const user = await open(SET);

  await click(user, "Lock round 3");
  next = ["e", "f", "c", "g"];
  await click(user, "Regenerate unlocked");

  await waitFor(() => expect(titles()).toEqual(["Goal e", "Goal f", "Goal c", "Goal g"]));
  expect(requests[0]!.get("locked")).toBe("3:c");
  expect(requests[0]!.get("exclude")).toBe("a,b,d");
  expect(screen.getByRole("button", { name: "Lock round 3" }).getAttribute("aria-pressed")).toBe("true");
});

it("shows the API's reason and keeps the goals when a set can't be made", async () => {
  const user = await open(SET);

  next = { error: "Not enough different goals fit these choices." };
  await click(user, "Swap round 1");

  expect((await screen.findByRole("alert")).textContent).toBe("Not enough different goals fit these choices.");
  expect(titles()).toEqual(["Goal a", "Goal b", "Goal c", "Goal d"]);
});

it("explains a link it can't use", async () => {
  await open("/game?r1=a&r2=b&r3=c&r4=gone&side=green");
  expect(screen.getByRole("alert").textContent).toMatch(/isn’t in the catalog/);
});

it("copies the share link", async () => {
  const user = await open(SET);
  await click(user, "Copy link");

  await screen.findByRole("button", { name: "Link copied" });
  expect(await navigator.clipboard.readText()).toBe(window.location.origin + SET);
});
