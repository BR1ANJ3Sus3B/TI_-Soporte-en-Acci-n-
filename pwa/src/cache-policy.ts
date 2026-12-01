export function isPublicApiRequest(request: Pick<Request, 'method' | 'headers' | 'credentials'>, url: URL, apiBase: string | undefined, paths: string[], origin: string): boolean {
  if (request.method !== 'GET' || request.headers.has('Authorization') || request.credentials === 'include' || !apiBase) return false;
  const base = new URL(apiBase, origin);
  if (url.origin !== base.origin) return false;
  return paths.filter(Boolean).some((path) => {
    const target = new URL(`${apiBase.replace(/\/$/, '')}${path}`, origin);
    return url.pathname === target.pathname || ((path.endsWith('/missions') || path.endsWith('/guides')) && url.pathname.startsWith(target.pathname + '/'));
  });
}
