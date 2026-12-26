import type { Choices } from "./choices";
import type { Game, Goal } from "./game";

/** A failed request, with a message that can be shown as it is. */
export class ApiError extends Error {}

export async function fetchGoals(): Promise<Goal[]> {
  return (await get<{ goals: Goal[] }>("/api/goals")).goals;
}

export interface GenerateRequest {
  game: Game;
  choices: Pick<Choices, "sources" | "allowNoGoal" | "duetGoals">;
  /** Goal IDs to keep, by round. */
  locked: Map<number, string>;
  /** Goal IDs to leave out, most important first. */
  exclude: string[];
}

export async function generateGoals(request: GenerateRequest): Promise<Goal[]> {
  return (await get<{ goals: Goal[] }>(`/api/goal-sets/generate?${generateQuery(request)}`)).goals;
}

export function generateQuery({ game, choices, locked, exclude }: GenerateRequest): string {
  const query = new URLSearchParams({ mode: game.mode, sets: game.sets.join(","), sources: choices.sources.join(",") });

  if (game.side) query.set("side", game.side);
  if (game.modules.length > 0) query.set("modules", game.modules.join(","));
  if (game.mode === "duet") query.set("duetGoals", String(choices.duetGoals));
  if (choices.allowNoGoal) query.set("allowNoGoal", "true");
  if (locked.size > 0) query.set("locked", [...locked].map(([round, id]) => `${round}:${id}`).join(","));
  if (exclude.length > 0) query.set("exclude", [...new Set(exclude)].join(","));

  return query.toString();
}

async function get<T>(url: string): Promise<T> {
  let response: Response;
  try {
    response = await fetch(url);
  } catch {
    throw new ApiError("Couldn't reach the site. Check your connection and try again.");
  }

  const body = await response.json().catch(() => null);
  if (response.ok && body) return body as T;

  // The API's 400 messages are written for people. Anything else isn't.
  throw new ApiError(
    response.status === 400 && typeof body?.error === "string" ? body.error : "Something went wrong. Try again in a moment.",
  );
}
