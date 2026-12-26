import { type ReactNode, useCallback, useEffect, useState } from "react";
import { AboutPage } from "./AboutPage";
import { ApiError, fetchGoals } from "./api";
import { CatalogPage, GoalPage } from "./CatalogPages";
import type { Goal } from "./game";
import { GamePage } from "./GamePage";
import { Link, useLocation } from "./navigation";

export function App() {
  const { path, query } = useLocation();
  const [goals, setGoals] = useState<Goal[] | null>(null);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(() => {
    setError(null);
    fetchGoals().then(setGoals, (failure) =>
      setError(failure instanceof ApiError ? failure.message : "Something went wrong. Try again in a moment."),
    );
  }, []);

  useEffect(load, [load]);

  const { title, page } = route(path, query);

  useEffect(() => {
    document.title = title ? `${title} | Wingspan Companion` : "Wingspan Companion";
  }, [title]);

  function route(path: string, query: string): { title?: string; page: ReactNode } {
    if (path === "/about") return { title: "About", page: <AboutPage /> };

    const goalId = /^\/goals\/([^/]+)$/.exec(path)?.[1];
    if (!goalId && !["/", "/game", "/goals"].includes(path)) return NOT_FOUND;

    if (error)
      return {
        page: (
          <div className="page">
            <p className="error" role="alert">
              {error}
            </p>
            <button type="button" onClick={load}>
              Try again
            </button>
          </div>
        ),
      };

    if (!goals) return { page: <p className="page hint">Loading goals…</p> };
    if (path === "/goals") return { title: "All goals", page: <CatalogPage goals={goals} /> };

    if (goalId) {
      const goal = goals.find((goal) => goal.id === goalId);
      return goal ? { title: goal.title, page: <GoalPage goal={goal} /> } : NOT_FOUND;
    }

    return { page: <GamePage goals={goals} query={path === "/game" ? query || "?" : ""} /> };
  }

  const current = (href: string) => (path === href || (href === "/" && path === "/game") ? "page" : undefined);

  return (
    <>
      <header className="site-header">
        <Link href="/" className="site-name">
          Wingspan Companion
        </Link>
        <nav aria-label="Main">
          <Link href="/" aria-current={current("/")}>
            New game
          </Link>
          <Link href="/goals" aria-current={current("/goals")}>
            All goals
          </Link>
          <Link href="/about" aria-current={current("/about")}>
            About
          </Link>
        </nav>
      </header>
      <main>{page}</main>
      <footer className="site-footer">
        Unofficial fan project. Not affiliated with or endorsed by Stonemaier Games. <em>Wingspan</em> is a trademark of Stonemaier
        Games.
      </footer>
    </>
  );
}

const NOT_FOUND = {
  title: "Not found",
  page: (
    <div className="page">
      <h1>Page not found</h1>
      <p>
        <Link href="/">Start a new game</Link> or <Link href="/goals">look through the goals</Link>.
      </p>
    </div>
  ),
};
