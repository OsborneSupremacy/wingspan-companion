import { expect, it, test } from "vitest";
import { cardFace, iconRows } from "./cardFace";

test.each([
  ["In", ["egg", "habitat-forest"], ["egg"], ["habitat-forest"]],
  ["With", ["nest-bowl", "bird-card", "egg"], ["nest-bowl", "bird-card"], ["egg"]],
  ["Sets of", ["egg", "egg"], [], ["egg", "egg"]],
  ["Brown powers", ["power-brown"], ["power-brown"], []],
  ["Most cards on", ["hand-cards"], ["hand-cards"], []],
])("%s goes in the right place", (cardLabel, icons, above, below) =>
  expect(cardFace({ cardLabel, icons })).toEqual({ above, label: cardLabel, below }),
);

it("puts up to three icons in a row, and four in pairs", () => {
  expect(iconRows(["a", "b", "c"])).toEqual([["a", "b", "c"]]);
  expect(iconRows(["a", "b", "c", "d"])).toEqual([["a", "b"], ["c", "d"]]);
});
