/** What the visitor chose, and the goals they've had recently. Both live in localStorage (SPEC §5.4). */

import { type Game, type Mode, SETS, type Side, type SourceType } from "./game";

export interface Choices {
  mode: Mode;
  /** Not remembered between visits: players switch sides from game to game, so the app asks. */
  side: Side | null;
  sets: string[];
  hummingbirds: boolean;
  duetGoals: number;
  sources: SourceType[];
  avoidRecent: boolean;
  allowNoGoal: boolean;
}

export const DEFAULT_CHOICES: Choices = {
  mode: "standard",
  side: null,
  sets: [],
  hummingbirds: false,
  duetGoals: 2,
  sources: ["official", "fan", "generated"],
  avoidRecent: true,
  allowNoGoal: false,
};

const CHOICES_KEY = "choices";
const RECENT_KEY = "recent-goals";

/** How many goal sets to remember. More would rule out most of a small catalog. */
const RECENT_SETS = 5;

/** The game these choices describe. The core set is always in use, and duet mode comes with Asia. */
export function toGame(choices: Choices): Game {
  const sets = Object.keys(SETS).filter(
    (set) => set === "core" || choices.sets.includes(set) || (set === "asia" && choices.mode === "duet"),
  );

  return {
    mode: choices.mode,
    side: choices.mode === "duet" ? null : choices.side,
    sets,
    modules: choices.hummingbirds && sets.includes("americas") ? ["hummingbirds"] : [],
  };
}

/** The same choices, changed to describe this game. Core, and Asia in duet mode, are implied by toGame. */
export function withGame(choices: Choices, { mode, side, sets, modules }: Game): Choices {
  return {
    ...choices,
    mode,
    side,
    sets: sets.filter((set) => set !== "core" && !(set === "asia" && mode === "duet")),
    hummingbirds: modules.includes("hummingbirds"),
  };
}

export function loadChoices(): Choices {
  const saved = read(CHOICES_KEY);
  if (typeof saved !== "object" || saved === null) return DEFAULT_CHOICES;

  // Saved by an older version, or edited by hand: keep only values that still make sense.
  const { mode, sets, hummingbirds, duetGoals, sources, avoidRecent, allowNoGoal } = saved as Record<string, unknown>;
  const knownSources = strings(sources).filter((source): source is SourceType =>
    (DEFAULT_CHOICES.sources as string[]).includes(source),
  );

  return {
    mode: mode === "duet" ? "duet" : "standard",
    side: null,
    sets: strings(sets).filter((set) => set in SETS),
    hummingbirds: hummingbirds === true,
    duetGoals: typeof duetGoals === "number" && [0, 1, 2, 3, 4].includes(duetGoals) ? duetGoals : DEFAULT_CHOICES.duetGoals,
    sources: knownSources.length > 0 ? knownSources : DEFAULT_CHOICES.sources,
    avoidRecent: avoidRecent !== false,
    allowNoGoal: allowNoGoal === true,
  };
}

export function saveChoices({ side: _, ...choices }: Choices): void {
  write(CHOICES_KEY, choices);
}

/** Recent goal sets, newest first. */
export function loadRecent(): string[][] {
  const saved = read(RECENT_KEY);
  return Array.isArray(saved) ? saved.map(strings).filter((set) => set.length > 0) : [];
}

/** Remembers a goal set. A swap passes the set it replaces, so that trying a few doesn't fill the list. */
export function rememberSet(goalIds: string[], replaces: string[] = []): string[][] {
  const same = (a: string[], b: string[]) => a.join() === b.join();
  const others = loadRecent().filter((set) => !same(set, goalIds) && !same(set, replaces));
  const recent = [goalIds, ...others].slice(0, RECENT_SETS);
  write(RECENT_KEY, recent);
  return recent;
}

export function clearRecent(): void {
  write(RECENT_KEY, []);
}

function strings(value: unknown): string[] {
  return Array.isArray(value) ? value.filter((item) => typeof item === "string") : [];
}

// Storage can be blocked or full. The app works without it, so that's never an error.
function read(key: string): unknown {
  try {
    return JSON.parse(localStorage.getItem(key) ?? "null");
  } catch {
    return null;
  }
}

function write(key: string, value: unknown): void {
  try {
    localStorage.setItem(key, JSON.stringify(value));
  } catch {
    // Not remembered, then.
  }
}
