import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';

/**
 * The running API's version, shown in the Security window.
 * Contract: docs/ARCHITECTURE.md, section "Endpoints" (`GET /api/version`).
 */
export const VERSION_API = '/api/version';

@Injectable({ providedIn: 'root' })
export class VersionApi {
  private readonly http = inject(HttpClient);

  get(): Observable<string> {
    return this.http.get<{ version: string }>(VERSION_API).pipe(map((body) => body.version));
  }
}
