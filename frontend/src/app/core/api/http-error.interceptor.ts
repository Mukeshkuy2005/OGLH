import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';
import { getErrorMessage } from './error.utils';

export const httpErrorInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const message = getErrorMessage(error);
      (error as HttpErrorResponse & { apiMessage?: string }).apiMessage = message;
      console.error('HTTP Error:', error.status, message);
      return throwError(() => error);
    })
  );
};
