import type { Goal } from "./game";

export function testGoal(id: string, changes: Partial<Goal> = {}): Goal {
  return {
    id,
    title: `Goal ${id}`,
    cardLabel: id,
    icons: [],
    notes: `Notes for ${id}.`,
    friendlyVariant: null,
    tiebreaker: null,
    source: { type: "official", set: "core", credit: null },
    requiresSets: [],
    requiresModules: [],
    modes: ["standard", "duet"],
    scoringSides: ["green", "blue"],
    category: "eggs",
    difficulty: null,
    ...changes,
  };
}
