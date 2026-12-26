import { type ReactNode, useState } from "react";
import { categoryName, type Goal, SETS, SOURCES } from "./game";
import { GoalCard, GoalNotes } from "./GoalCard";
import { Link } from "./navigation";

type Filters = Record<"set" | "category" | "source" | "play" | "difficulty", string>;

const NO_FILTERS: Filters = { set: "", category: "", source: "", play: "", difficulty: "" };

// Kept outside the page, so that coming back from a goal doesn't lose them.
let lastFilters = NO_FILTERS;

export function CatalogPage({ goals }: { goals: Goal[] }) {
  const [filters, setFilters] = useState(lastFilters);

  function change(next: Filters) {
    lastFilters = next;
    setFilters(next);
  }

  const options = (values: (string | null)[]) => [...new Set(values.filter((value) => value !== null))];
  const difficulties = options(goals.map((goal) => goal.difficulty?.toString() ?? null)).sort();
  const matches = goals.filter(
    (goal) =>
      (!filters.set || goal.source.set === filters.set) &&
      (!filters.category || goal.category === filters.category) &&
      (!filters.source || goal.source.type === filters.source) &&
      (!filters.play ||
        (filters.play === "duet" ? goal.modes.includes("duet") : (goal.scoringSides as string[]).includes(filters.play))) &&
      (!filters.difficulty || String(goal.difficulty) === filters.difficulty),
  );

  const select = (name: keyof Filters, label: string, choices: (readonly [string, string])[]) => (
    <label>
      {label}
      <select value={filters[name]} onChange={(event) => change({ ...filters, [name]: event.target.value })}>
        <option value="">Any</option>
        {choices.map(([value, text]) => (
          <option key={value} value={value}>
            {text}
          </option>
        ))}
      </select>
    </label>
  );

  return (
    <div className="page">
      <h1>All goals</h1>
      <div className="filters">
        {select("set", "Set", Object.entries(SETS))}
        {select("category", "Category", options(goals.map((goal) => goal.category)).sort().map((id) => [id, categoryName(id)]))}
        {select("source", "Source", options(goals.map((goal) => goal.source.type)).map((id) => [id, SOURCES[id as keyof typeof SOURCES]]))}
        {select("play", "Works on", [["green", "Green side"], ["blue", "Blue side"], ["duet", "Duet board"]])}
        {difficulties.length > 0 && select("difficulty", "Difficulty", difficulties.map((level) => [level, level]))}
      </div>
      <p className="hint" role="status">
        {matches.length === 0 ? "No goals match these filters." : `${matches.length} ${matches.length === 1 ? "goal" : "goals"}`}
        {Object.values(filters).some(Boolean) && (
          <button type="button" className="text-button" onClick={() => change(NO_FILTERS)}>
            Clear filters
          </button>
        )}
      </p>
      <ul className="catalog">
        {matches.map((goal) => (
          <li key={goal.id}>
            <Link href={`/goals/${goal.id}`}>
              <GoalCard goal={goal} size={132} />
              <span>{goal.title}</span>
            </Link>
          </li>
        ))}
      </ul>
    </div>
  );
}

export function GoalPage({ goal }: { goal: Goal }) {
  const duetOnly = !goal.modes.includes("standard");
  const worksOn = [
    ...goal.scoringSides.map((side) => (side === "green" ? "Green side" : "Blue side")),
    ...(goal.modes.includes("duet") ? [duetOnly ? "Duet board only" : "Duet board"] : []),
  ];

  const facts: [string, ReactNode][] = [
    ["Source", goal.source.set ? `${SOURCES[goal.source.type]}, ${SETS[goal.source.set]}` : SOURCES[goal.source.type]],
    ["Works on", worksOn.join(", ")],
    ["Category", categoryName(goal.category)],
  ];
  if (goal.requiresModules.includes("hummingbirds")) facts.push(["Needs", "Hummingbirds"]);
  if (goal.difficulty) facts.push(["Difficulty", `${goal.difficulty} of 5`]);

  return (
    <div className="page">
      <p>
        <Link href="/goals">All goals</Link>
      </p>
      <div className="goal">
        <GoalCard goal={goal} size={256} />
        <div>
          <h1>{goal.title}</h1>
          <GoalNotes goal={goal} />
          <dl>
            {facts.map(([name, value]) => (
              <div key={name}>
                <dt>{name}</dt>
                <dd>{value}</dd>
              </div>
            ))}
          </dl>
        </div>
      </div>
    </div>
  );
}
