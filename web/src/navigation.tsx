import { type AnchorHTMLAttributes, type MouseEvent, useSyncExternalStore } from "react";

const listeners = new Set<() => void>();

function subscribe(listener: () => void) {
  listeners.add(listener);
  window.addEventListener("popstate", listener);
  return () => {
    listeners.delete(listener);
    window.removeEventListener("popstate", listener);
  };
}

/** The current path and query string. */
export function useLocation(): { path: string; query: string } {
  const url = useSyncExternalStore(subscribe, () => window.location.pathname + window.location.search);
  const start = url.indexOf("?");
  return start < 0 ? { path: url, query: "" } : { path: url.slice(0, start), query: url.slice(start) };
}

export function navigate(to: string): void {
  window.history.pushState(null, "", to);
  for (const listener of listeners) listener();
}

/** A link that changes page without reloading. Opening it in a new tab still works. */
export function Link({ href, ...rest }: AnchorHTMLAttributes<HTMLAnchorElement> & { href: string }) {
  function onClick(event: MouseEvent) {
    if (event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
    event.preventDefault();
    navigate(href);
    window.scrollTo(0, 0);
  }

  return <a href={href} onClick={onClick} {...rest} />;
}
