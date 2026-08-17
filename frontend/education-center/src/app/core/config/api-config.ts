export function apiOrigin(): string {
  if (typeof window === 'undefined') return 'http://localhost:5080';
  const { hostname, port } = window.location;
  if (hostname === 'localhost' && port && port !== '5080') {
    return 'http://localhost:5080';
  }
  return window.location.origin;
}

export function apiUrl(path: string): string {
  const normalized = path.startsWith('/') ? path : `/${path}`;
  if (typeof window === 'undefined') return `http://localhost:5080${normalized}`;
  const { hostname, port } = window.location;
  if (hostname === 'localhost' && port && port !== '5080') {
    return `http://localhost:5080${normalized}`;
  }
  return normalized;
}

export function assetUrl(path: string): string {
  if (!path) return path;
  if (path.startsWith('http')) return path;
  const normalized = path.startsWith('/') ? path : `/${path}`;
  return `${apiOrigin()}${normalized}`;
}
