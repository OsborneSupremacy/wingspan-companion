/** The game rules the browser needs. The API makes the real decisions (SPEC §5). */

export type Mode = "standard" | "duet";
export type Side = "green" | "blue";
export type SourceType = "official" | "fan" | "generated";

/** A goal as the API returns it. */
export interface Goal {
  id: string;
  title: string;
  cardLabel: string;
  icons: string[];
  notes: string | null;
  friendlyVariant: string | null;
  tiebreaker: string | null;
  source: { type: SourceType; set: string | null; credit: string | null };
  requiresSets: string[];
  requiresModules: string[];
  modes: Mode[];
  scoringSides: Side[];
  category: string;
  difficulty: number | null;
}

/** What a goal set is for. Duet games have no side. */
export interface Game {
  mode: Mode;
  side: Side | null;
  sets: string[];
  modules: string[];
}

export interface GoalSetLink extends Game {
  /** Four goal IDs, in round order. */
  goalIds: string[];
}

export const ROUNDS = [1, 2, 3, 4] as const;

export const SETS: Record<string, string> = {
  core: "Core",
  european: "European Expansion",
  oceania: "Oceania Expansion",
  asia: "Asia",
  americas: "Americas Expansion",
};

const MODULES = ["hummingbirds"];

export const SOURCES: Record<SourceType, string> = {
  official: "Official",
  fan: "Fan-made",
  generated: "Generated",
};

/** Writes a share link's query string. Must match GoalSetLink.cs, which reads it to make the PDF. */
export function writeLink(link: GoalSetLink): string {
  const parts = link.goalIds.map((id, index) => `r${index + 1}=${encodeURIComponent(id)}`);

  if (link.mode === "duet") parts.push("mode=duet");
  if (link.side) parts.push(`side=${link.side}`);
  if (link.sets.length > 0) parts.push(`sets=${link.sets.join(",")}`);
  if (link.modules.length > 0) parts.push(`modules=${link.modules.join(",")}`);

  return parts.join("&");
}

/** Reads a share link's query string, or returns null if it isn't valid. Doesn't check that the goals exist. */
export function readLink(query: string): GoalSetLink | null {
  const values = new URLSearchParams(query);
  const goalIds = ROUNDS.map((round) => values.get(`r${round}`)?.trim() ?? "");
  const mode = values.get("mode") ?? "standard";
  const side = values.get("side");
  const sets = splitList(values.get("sets"));
  const modules = splitList(values.get("modules"));

  if (goalIds.includes("") || !sets.every((set) => set in SETS) || !modules.every((module) => MODULES.includes(module)))
    return null;

  if (mode === "standard" && (side === "green" || side === "blue")) return { goalIds, mode, side, sets, modules };
  if (mode === "duet" && side === null) return { goalIds, mode, side, sets, modules };
  return null;
}

/** Whether a goal works in a game: hard rule 1 in SPEC §5.2. */
export function isPlayable(goal: Goal, game: Game): boolean {
  const duetOnly = !goal.modes.includes("standard");

  return (
    goal.modes.includes(game.mode) &&
    goal.requiresSets.every((set) => game.sets.includes(set)) &&
    goal.requiresModules.every((module) => game.modules.includes(module)) &&
    // The duet board ranks players the way the green side does.
    (duetOnly || goal.scoringSides.includes(game.side ?? "green"))
  );
}

export function describeGame(game: Game): string {
  const parts = [game.side ? `Standard game, ${game.side} side` : "Duet game"];
  parts.push(game.sets.map((set) => SETS[set]).join(", "));
  if (game.modules.includes("hummingbirds")) parts.push("Hummingbirds");
  return parts.filter(Boolean).join(" · ");
}

/** "bird-attributes" becomes "Bird attributes". */
export function categoryName(category: string): string {
  const words = category.replaceAll("-", " ");
  return words.charAt(0).toUpperCase() + words.slice(1);
}

function splitList(value: string | null): string[] {
  return (value ?? "").split(",").map((item) => item.trim()).filter(Boolean);
}
