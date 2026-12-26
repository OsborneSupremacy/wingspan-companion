import type { Goal } from "./game";

/** What goes where on a card: icons, then the label, then any remaining icons. */
export interface CardFace {
  above: string[];
  label: string;
  below: string[];
}

/** A label such as "In", "With no" or "…at least one of your", which an icon has to finish. */
const LEADS_INTO_ICON = /\b(in|on|with|with no|your)$/i;

/** The same layout as CardFace.cs, so the preview matches the printed card. */
export function cardFace({ cardLabel: label, icons }: Pick<Goal, "cardLabel" | "icons">): CardFace {
  // "Sets of" introduces its icons.
  if (/ of$/i.test(label)) return { above: [], label, below: icons };

  if (icons.length < 2 || !LEADS_INTO_ICON.test(label)) return { above: icons, label, below: [] };

  // "bowl nest, bird WITH egg": the bird, if there is one, ends the first half.
  const split = Math.max(icons.indexOf("bird-card"), 0) + 1;
  return { above: icons.slice(0, split), label, below: icons.slice(split) };
}

/** Up to three icons share a row; four make two pairs. */
export function iconRows(icons: string[]): string[][] {
  const width = icons.length === 4 ? 2 : 3;
  const rows: string[][] = [];
  for (let start = 0; start < icons.length; start += width) rows.push(icons.slice(start, start + width));
  return rows;
}
