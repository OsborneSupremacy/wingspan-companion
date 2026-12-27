import { useEffect, useRef, useState } from "react";
import { ApiError, type GenerateRequest, generateGoals } from "./api";
import { ChoicesForm } from "./ChoicesForm";
import { type Choices, clearRecent, loadChoices, loadRecent, rememberSet, saveChoices, toGame, withGame } from "./choices";
import { describeGame, type Game, type Goal, isPlayable, readLink, ROUNDS, type SourceType, writeLink } from "./game";
import { GoalCard, GoalNotes } from "./GoalCard";
import { Link, navigate } from "./navigation";

/**
 * Choosing, generating, swapping and printing. The goal set on show is always the one in the address bar,
 * so reloading, sharing and the back button all work.
 */
export function GamePage({ goals, query }: { goals: Goal[]; query: string }) {
  const link = readLink(query);
  const found = link?.goalIds.map((id) => goals.find((goal) => goal.id === id)) ?? [];
  const shown = link && found.every((goal) => goal !== undefined) ? found : null;

  // A link's game fills in the form, so regenerating makes another set for that game. It isn't saved until the
  // visitor changes something, so opening someone else's link leaves their own choices alone.
  const [choices, setChoices] = useState<Choices>(() => (link ? withGame(loadChoices(), link) : loadChoices()));
  const [recent, setRecent] = useState(loadRecent);
  const [locked, setLocked] = useState<string[]>([]);
  // Goals swapped out on this visit, newest first, so that swapping again doesn't bring them back.
  const [rejected, setRejected] = useState<string[]>([]);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<{ message: string; from: "form" | "board" } | null>(null);
  const [status, setStatus] = useState("");
  const [copied, setCopied] = useState(false);
  const heading = useRef<HTMLHeadingElement>(null);

  // A message about the last goal set would be wrong for a new one.
  useEffect(() => {
    setCopied(false);
    setError(null);
  }, [query]);

  const chosenGame = toGame(choices);
  const board = link && shown ? link : chosenGame;
  const isLocked = (goal: Goal) => locked.includes(goal.id);
  const allLocked = shown?.every(isLocked) ?? false;

  async function generate(from: "form" | "board", game: Game, keep: Map<number, string>, dropped: string[]): Promise<Goal[] | null> {
    const request: GenerateRequest = {
      game,
      choices,
      locked: keep,
      exclude: [...dropped, ...rejected, ...(choices.avoidRecent ? recent.flat() : [])],
    };

    setBusy(true);
    setError(null);
    try {
      const generated = await generateGoals(request);
      const goalIds = generated.map((goal) => goal.id);
      const isSwap = keep.size === ROUNDS.length - 1;
      setRecent(rememberSet(goalIds, isSwap ? link?.goalIds : []));
      navigate(`/game?${writeLink({ ...game, goalIds })}`);
      return generated;
    } catch (failure) {
      if (!(failure instanceof ApiError)) throw failure;
      setError({ message: failure.message, from });
      return null;
    } finally {
      setBusy(false);
    }
  }

  async function generateAll(from: "form" | "board") {
    if (choices.mode === "standard" && !choices.side) {
      setError({ message: "Choose which side of the goal board you’re using.", from });
      return;
    }
    if (!choices.sources.some((source) => goals.some((goal) => goal.source.type === source))) {
      setError({ message: "Choose at least one kind of goal under “Goals from”.", from });
      return;
    }

    const current = shown ?? [];
    const keep = new Map(
      current.flatMap((goal, index) => (isLocked(goal) && isPlayable(goal, chosenGame) ? [[index + 1, goal.id] as const] : [])),
    );
    if (keep.size === ROUNDS.length) {
      setError({ message: "Every goal is locked. Unlock at least one to replace it.", from });
      return;
    }

    const kept = [...keep.values()];
    const misfits = current.filter((goal) => isLocked(goal) && !kept.includes(goal.id));
    const generated = await generate(from, chosenGame, keep, current.map((goal) => goal.id).filter((id) => !kept.includes(id)));
    if (!generated) return;

    setLocked(kept);
    setStatus(
      misfits.length > 0
        ? `Replaced ${misfits.map((goal) => goal.title).join(" and ")}: locked, but not playable with your new choices.`
        : "",
    );
    // The goals appear above the form on a phone.
    heading.current?.focus({ preventScroll: true });
    window.scrollTo(0, 0);
  }

  /** Swaps one goal, for the game this set was made for, whatever the form says now. */
  async function swap(round: number) {
    if (!link || !shown) return;
    const old = link.goalIds[round - 1]!;
    const keep = new Map(link.goalIds.flatMap((id, index) => (index + 1 === round ? [] : [[index + 1, id] as const])));
    const generated = await generate("board", link, keep, [old]);
    if (!generated) return;

    setRejected((ids) => [old, ...ids.filter((id) => id !== old)]);
    setLocked((ids) => ids.filter((id) => id !== old));
    setStatus(`Round ${round} is now ${generated[round - 1]!.title}.`);
  }

  async function copyLink() {
    try {
      await navigator.clipboard.writeText(window.location.href);
      setCopied(true);
    } catch {
      setError({ message: "Your browser didn’t allow copying. Copy the link from the address bar instead.", from: "board" });
    }
  }

  const sources = [...new Set(goals.map((goal) => goal.source.type))].sort(
    (a, b) => SOURCE_ORDER.indexOf(a) - SOURCE_ORDER.indexOf(b),
  );
  const outOfStep = link && shown && !sameGame(link, chosenGame);

  const boardSection = (
    <section key="board" className={`board board-${board.mode === "duet" ? "duet" : (board.side ?? "none")}`} aria-busy={busy}>
      <header>
        <h1 ref={heading} tabIndex={-1}>
          {shown ? "Your end-of-round goals" : "Four goals for your next game"}
        </h1>
        <p>{shown && link ? describeGame(link) : "Choose your game, then generate a balanced set and print it as 1-inch cards."}</p>
      </header>

      {query && !shown && (
        <p className="error" role="alert">
          {link ? "This link names a goal that isn’t in the catalog any more." : "This link is incomplete."} Generate a new set
          instead.
        </p>
      )}

      {shown && link && (
        <div className="actions">
          <a
            className="button primary"
            href={`/api/goal-sets/pdf?${writeLink(link)}`}
            target="_blank"
            rel="noreferrer"
            onClick={() => setRecent(rememberSet(link.goalIds))}
          >
            Print PDF
          </a>
          <button type="button" onClick={copyLink}>
            {copied ? "Link copied" : "Copy link"}
          </button>
          <button type="button" onClick={() => generateAll("board")} disabled={busy || allLocked}>
            {shown.some(isLocked) ? "Regenerate unlocked" : "Regenerate all"}
          </button>
        </div>
      )}

      {error?.from === "board" && (
        <p className="error" role="alert">
          {error.message}
        </p>
      )}
      <p className="status" role="status">
        {status}
      </p>

      <ol className="slots">
        {ROUNDS.map((round) => {
          const goal = shown?.[round - 1];
          return goal ? (
            <li key={round} className="slot">
              <GoalCard goal={goal} />
              <div className="slot-text">
                <p className="round">Round {round}</p>
                <h2>
                  <Link href={`/goals/${goal.id}`}>{goal.title}</Link>
                </h2>
                <GoalNotes goal={goal} />
                <div className="slot-actions">
                  <button type="button" onClick={() => swap(round)} disabled={busy || isLocked(goal)} aria-label={`Swap round ${round}`}>
                    Swap
                  </button>
                  <button
                    type="button"
                    aria-pressed={isLocked(goal)}
                    aria-label={`Lock round ${round}`}
                    onClick={() =>
                      setLocked((ids) => (ids.includes(goal.id) ? ids.filter((id) => id !== goal.id) : [...ids, goal.id]))
                    }
                  >
                    {isLocked(goal) ? "Locked" : "Lock"}
                  </button>
                </div>
              </div>
            </li>
          ) : (
            <li key={round} className="slot slot-empty">
              <div className="card-space" />
              <p className="round">Round {round}</p>
            </li>
          );
        })}
      </ol>

      {outOfStep && (
        <p className="board-hint">These goals were made for a different game from the one you’ve chosen. Regenerate to use your choices.</p>
      )}
    </section>
  );

  const form = (
    <ChoicesForm
      key="form"
      choices={choices}
      onChange={(next) => {
        setChoices(next);
        saveChoices(next);
        setError(null);
      }}
      sources={sources}
      recentCount={recent.length}
      onClearRecent={() => {
        clearRecent();
        setRecent([]);
      }}
      onSubmit={() => generateAll("form")}
      busy={busy}
      error={error?.from === "form" ? error.message : null}
    />
  );

  // On a phone, whichever comes first is on top: the form until there are goals to see.
  return <div className="game">{shown ? [boardSection, form] : [form, boardSection]}</div>;
}

const SOURCE_ORDER: SourceType[] = ["official", "fan", "generated"];

function sameGame(a: Game, b: Game): boolean {
  const key = (game: Game) => [game.mode, game.side, [...game.sets].sort(), game.modules].join("|");
  return key(a) === key(b);
}
