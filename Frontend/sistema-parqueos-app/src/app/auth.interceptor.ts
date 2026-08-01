import { HttpInterceptorFn } from '@angular/common/http';
import { Preferences } from '@capacitor/preferences';
import { from, switchMap } from 'rxjs';
import { STORAGE_KEYS } from './constants/storage.constants';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  return from(Preferences.get({ key: STORAGE_KEYS.token })).pipe(
    switchMap(({ value: token }) => {
      const solicitud = token
        ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
        : req;

      return next(solicitud);
    })
  );
};
