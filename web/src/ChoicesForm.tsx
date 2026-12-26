import type { ReactNode } from "react";
import { type Choices, toGame } from "./choices";
import { SETS, SOURCES, type SourceType } from "./game";

interface Props {
  choices: Choices;
  onChange: (choices: Choices) => void;
  /** The sources that have any goals. */
  sources: SourceType[];
  recentCount: number;
  onClearRecent: () => void;
  onSubmit: () => void;
  busy: boolean;
  error: string | null;
}

export function ChoicesForm({ choices, onChange, sources, recentCount, onClearRecent, onSubmit, busy, error }: Props) {
  const game = toGame(choices);
  const set = (change: Partial<Choices>) => onChange({ ...choices, ...change });
  const toggle = <T,>(list: T[], item: T) => (list.includes(item) ? list.filter((other) => other !== item) : [...list, item]);

  return (
    <form
      className="choices"
      onSubmit={(event) => {
        event.preventDefault();
        onSubmit();
      }}
    >
      <h2>Your game</h2>

      <Segments
        legend="Mode"
        value={choices.mode}
        options={[["standard", "Standard"], ["duet", "Duet"]]}
        onChange={(mode) => set({ mode })}
      />

      {choices.mode === "standard" ? (
        <Segments
          legend="Goal board side"
          value={choices.side}
          options={[["green", "Green"], ["blue", "Blue"]]}
          onChange={(side) => set({ side })}
          hint={
            choices.side === "green" ? "Players are ranked on each goal."
            : choices.side === "blue" ? "1 point for each qualifying item, up to 5."
            : "Which side are you playing this time?"
          }
        />
      ) : (
        <Segments
          legend="Duet goals"
          value={String(choices.duetGoals)}
          options={["0", "1", "2", "3", "4"].map((count) => [count, count])}
          onChange={(count) => set({ duetGoals: Number(count) })}
          hint="How many of the four use duet tokens."
        />
      )}

      <fieldset>
        <legend>Sets</legend>
        {Object.entries(SETS).map(([id, name]) => {
          const required = id === "core" || (id === "asia" && choices.mode === "duet");
          return (
            <Check
              key={id}
              checked={game.sets.includes(id)}
              disabled={required}
              onChange={() => set({ sets: toggle(choices.sets, id) })}
              hint={required ? (id === "core" ? "always included" : "needed for duet") : undefined}
            >
              {name}
            </Check>
          );
        })}
        {game.sets.includes("americas") && (
          <Check checked={choices.hummingbirds} onChange={() => set({ hummingbirds: !choices.hummingbirds })}>
            Playing with hummingbirds
          </Check>
        )}
      </fieldset>

      {sources.length > 1 && (
        <fieldset>
          <legend>Goals from</legend>
          {sources.map((source) => (
            <Check
              key={source}
              checked={choices.sources.includes(source)}
              onChange={() => set({ sources: toggle(choices.sources, source) })}
            >
              {SOURCES[source]}
            </Check>
          ))}
        </fieldset>
      )}

      <fieldset>
        <legend>Options</legend>
        <Check checked={choices.avoidRecent} onChange={() => set({ avoidRecent: !choices.avoidRecent })}>
          Avoid recent goals
        </Check>
        {recentCount > 0 && (
          <button type="button" className="text-button" onClick={onClearRecent}>
            Clear recent goals ({recentCount} {recentCount === 1 ? "set" : "sets"})
          </button>
        )}
        {game.sets.includes("oceania") && (
          <Check checked={choices.allowNoGoal} onChange={() => set({ allowNoGoal: !choices.allowNoGoal })}>
            Allow the “No goal” tile
          </Check>
        )}
      </fieldset>

      {error && (
        <p className="error" role="alert">
          {error}
        </p>
      )}
      <button className="primary" disabled={busy}>
        Generate goals
      </button>
    </form>
  );
}

interface SegmentsProps<T extends string> {
  legend: string;
  value: T | null;
  options: (readonly [T, string])[];
  onChange: (value: T) => void;
  hint?: string;
}

function Segments<T extends string>({ legend, value, options, onChange, hint }: SegmentsProps<T>) {
  return (
    <fieldset>
      <legend>{legend}</legend>
      <div className="segments">
        {options.map(([option, name]) => (
          <label key={option} className={`segment segment-${option}`}>
            <input type="radio" name={legend} checked={value === option} onChange={() => onChange(option)} />
            <span>{name}</span>
          </label>
        ))}
      </div>
      {hint && <p className="hint">{hint}</p>}
    </fieldset>
  );
}

interface CheckProps {
  checked: boolean;
  onChange: () => void;
  disabled?: boolean;
  hint?: string;
  children: ReactNode;
}

function Check({ checked, onChange, disabled, hint, children }: CheckProps) {
  return (
    <label className="check">
      <input type="checkbox" checked={checked} onChange={onChange} disabled={disabled} />
      <span>
        {children}
        {hint && <span className="hint"> ({hint})</span>}
      </span>
    </label>
  );
}
