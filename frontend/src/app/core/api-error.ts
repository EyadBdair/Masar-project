import { HttpErrorResponse } from '@angular/common/http';

/** Turns any failed API call into a sentence that can be shown to the user. */
export function apiError(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Something went wrong. Please try again.';
  }
  if (error.status === 0) {
    return 'Cannot reach the server. Please make sure the API is running.';
  }
  if (typeof error.error === 'string' && error.error && error.status < 500) {
    return error.error;
  }
  // ASP.NET Core validation errors: { errors: { Field: ["message"] } }
  const fields = error.error?.errors as Record<string, string[]> | undefined;
  const first = fields && Object.values(fields)[0]?.[0];
  if (first) return first;
  if (error.status === 401) return 'Your session has expired. Please sign in again.';
  if (error.status === 403) return 'You do not have permission to do this.';
  return 'The server could not complete the request. Please try again.';
}
