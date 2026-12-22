// Version route of the e2e mock: the authorized GET /api/version (docs/ARCHITECTURE.md, "Endpoints"). server.mjs lists
// the route order.

import { json } from '../http.mjs';

export const MOCK_VERSION = 'e2e-1.0.0';

export async function versionRoutes(req, res, url, session) {
  if (url.pathname !== '/api/version' || req.method !== 'GET') return false;
  session ? json(res, 200, { version: MOCK_VERSION }) : json(res, 401);
  return true;
}
