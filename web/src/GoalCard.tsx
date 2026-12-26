import type { CSSProperties } from "react";
import { cardFace, iconRows } from "./cardFace";
import type { Goal } from "./game";

const files = import.meta.glob<string>("../../assets/icons/*.svg", { eager: true, query: "?url", import: "default" });
const icons = Object.fromEntries(Object.entries(files).map(([path, url]) => [path.split("/").pop()!.replace(".svg", ""), url]));

const SET_MARKS: Record<string, string> = { core: "core", european: "EE", oceania: "OE", asia: "A", americas: "AM" };

/**
 * A preview of the printed card. Sizes in the CSS are in em, where 1em is one point on the 1-inch card,
 * so they match GoalSheet.cs at any size.
 */
export function GoalCard({ goal, size = 144 }: { goal: Goal; size?: number }) {
  const face = cardFace(goal);
  const rows = iconRows(face.above).length + iconRows(face.below).length;
  const nameStyle = rows === 0;
  // The PDF shrinks a card that's too full. Here, smaller icons make room for a three-line label.
  const iconSize = rows === 1 ? (face.label ? 26 : 40) : rows === 2 && face.label.length <= 24 ? 21 : 14.5;
  const labelSize = !nameStyle ? 7 : face.label.length > 24 ? 9 : 10.5;
  const duetOnly = !goal.modes.includes("standard");

  const drawIcons = (keys: string[]) =>
    iconRows(keys).map((row) => (
      <span className="card-icons" key={row.join()}>
        {row.map((key, index) => (
          // Three across have to share the card's width.
          <img key={index} src={icons[key]} alt="" style={{ width: `${row.length > 2 ? Math.min(iconSize, 19) : iconSize}em` }} />
        ))}
      </span>
    ));

  return (
    <div
      className={duetOnly ? "card card-duet" : "card"}
      style={{ "--card": `${size}px` } as CSSProperties}
      role="img"
      aria-label={`Card: ${goal.title}`}
    >
      <div className="card-face">
        {drawIcons(face.above)}
        {face.label && (
          <span className="card-label">
            <span style={{ fontSize: `${labelSize}em` }}>{face.label}</span>
          </span>
        )}
        {drawIcons(face.below)}
      </div>
      {goal.friendlyVariant && <Star className="card-star" />}
      <div className="card-mark">
        <span>{goal.source.type === "official" ? SET_MARKS[goal.source.set ?? ""] : goal.source.type === "fan" ? "fan" : "gen"}</span>
        {goal.scoringSides.map((side) => (
          <i key={side} className={`dot dot-${side}`} />
        ))}
      </div>
    </div>
  );
}

/** Marks a friendly variant. */
export function Star({ className }: { className?: string }) {
  return (
    <svg className={className} viewBox="0 0 10 10" aria-hidden="true">
      <path d="M5 0 L6.3 3.7 L10 5 L6.3 6.3 L5 10 L3.7 6.3 L0 5 L3.7 3.7 Z" fill="currentColor" />
    </svg>
  );
}

/** The rules printed beside a card. */
export function GoalNotes({ goal }: { goal: Goal }) {
  return (
    <div className="notes">
      {goal.notes && <p>{goal.notes}</p>}
      {goal.tiebreaker && (
        <p>
          <strong>Tiebreaker:</strong> {goal.tiebreaker}
        </p>
      )}
      {goal.friendlyVariant && (
        <p>
          <Star className="star" /> <strong>Friendly variant:</strong> {goal.friendlyVariant}
        </p>
      )}
      {goal.source.credit && <p className="credit">{goal.source.credit}</p>}
    </div>
  );
}
