import { HttpErrorResponse } from '@angular/common/http';

/** Standard API error response from backend */
export interface ApiErrorBody {
  message?: string;
  errors?: Record<string, string[]>;
  statusCode?: number;
}

/**
 * Extracts a user-friendly error message from an HTTP error.
 * Handles: ApiErrorResponse, FluentValidation/ProblemDetails, and fallbacks.
 */
export function getErrorMessage(error: unknown, fallback = 'An unexpected error occurred.'): string {
  if (!error) return fallback;
  const err = error as HttpErrorResponse & { apiMessage?: string };
  // Prefer normalized message attached by interceptor
  if (err.apiMessage) return err.apiMessage;
  const body = err?.error;
  if (body && typeof body === 'object') {
    // Standard ApiErrorResponse: { message, errors?, statusCode? }
    if (typeof body.message === 'string') return body.message;
    // ProblemDetails / FluentValidation: { title, errors: { field: [msg] } }
    if (typeof body.title === 'string') return body.title;
    if (body.errors && typeof body.errors === 'object') {
      const msgs = Object.values(body.errors).flat().filter(Boolean) as string[];
      if (msgs.length > 0) return msgs.join(' ');
    }
    // Generic { detail } or similar
    if (typeof body.detail === 'string') return body.detail;
  }
  if (typeof err?.message === 'string') return err.message;
  if (typeof error === 'string') return error;
  return fallback;
}
