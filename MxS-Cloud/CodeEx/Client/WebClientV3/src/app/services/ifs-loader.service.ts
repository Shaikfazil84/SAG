import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { map } from 'rxjs/operators';

/**
 * Shared service to manage IFS processing loader state.
 * When ReprocessIFS or UpdateConfig API is called, the caller sets the
 * loading session ID via startLoading(sessionId). The IFS tab subscribes
 * and shows the loader only when its active Configuration.Id matches.
 */
@Injectable({ providedIn: 'root' })
export class IfsLoaderService {
  private _loadingSessions$ = new BehaviorSubject<Set<string>>(new Set());

  /** Observable of all currently-loading session IDs */
  get loadingSessions$(): Observable<Set<string>> {
    return this._loadingSessions$.asObservable();
  }

  /** Returns an observable that emits true when the given sessionId is loading */
  isLoading$(sessionId: string): Observable<boolean> {
    return this._loadingSessions$.pipe(
      map(sessions => sessions.has(sessionId))
    );
  }

  /** Check synchronously if a session is currently loading */
  isLoading(sessionId: string): boolean {
    return this._loadingSessions$.value.has(sessionId);
  }

  /** Mark a session as loading (call before API request) */
  startLoading(sessionId: string): void {
    const current = new Set(this._loadingSessions$.value);
    current.add(sessionId);
    this._loadingSessions$.next(current);
  }

  /** Mark a session as done loading (call on API success/error) */
  stopLoading(sessionId: string): void {
    const current = new Set(this._loadingSessions$.value);
    current.delete(sessionId);
    this._loadingSessions$.next(current);
  }
}
