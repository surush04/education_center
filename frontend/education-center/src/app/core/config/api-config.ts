function isLocalDevHost(hostname: string): boolean {
  return hostname === 'localhost' || hostname === '127.0.0.1';
}

declare global {
  interface Window {
    APP_CONFIG?: { apiUrl?: string };
  }
}

/** Resolved API origin (no trailing slash). */
export function apiOrigin(): string {
  const configured = window.APP_CONFIG?.apiUrl?.trim();
  if (configured) return configured.replace(/\/$/, '');

  if (typeof window === 'undefined') return 'http://localhost:5080';

  const { hostname, port, origin } = window.location;
  if (isLocalDevHost(hostname) && port && port !== '5080') {
    return 'http://localhost:5080';
  }
  return origin;
}

export function apiUrl(path: string): string {
  const normalized = path.startsWith('/') ? path : `/${path}`;
  return `${apiOrigin()}${normalized}`;
}

export function assetUrl(path: string): string {
  if (!path) return path;
  if (path.startsWith('http')) return path;
  const normalized = path.startsWith('/') ? path : `/${path}`;
  return `${apiOrigin()}${normalized}`;
}
