import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Preferences } from '@capacitor/preferences';
import { jwtDecode } from 'jwt-decode';
import { Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { API_ENDPOINTS } from '../constants/api.constants';
import { STORAGE_KEYS } from '../constants/storage.constants';
import { Respuesta } from '../interfaces/respuesta.interface';
import { TokenPayload } from '../interfaces/token-payload.interface';
import { LoginRequest, LoginResponse } from '../models/auth.model';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly baseUrl = `${environment.apiUrl}/${API_ENDPOINTS.auth}`;

  constructor(private http: HttpClient) {}

  login(credenciales: LoginRequest): Observable<Respuesta<LoginResponse>> {
    return this.http.post<Respuesta<LoginResponse>>(`${this.baseUrl}/login`, credenciales).pipe(
      tap((respuesta) => {
        if (respuesta.exitoso) {
          void this.guardarSesion(respuesta.datos);
        }
      })
    );
  }

  private async guardarSesion(datos: LoginResponse): Promise<void> {
    await Preferences.set({ key: STORAGE_KEYS.token, value: datos.token });
    await Preferences.set({ key: STORAGE_KEYS.usuario, value: datos.usuario });
  }

  async logout(): Promise<void> {
    await Preferences.remove({ key: STORAGE_KEYS.token });
    await Preferences.remove({ key: STORAGE_KEYS.usuario });
  }

  async obtenerToken(): Promise<string | null> {
    const { value } = await Preferences.get({ key: STORAGE_KEYS.token });
    return value;
  }

  async obtenerUsuario(): Promise<string | null> {
    const { value } = await Preferences.get({ key: STORAGE_KEYS.usuario });
    return value;
  }

  async estaAutenticado(): Promise<boolean> {
    const token = await this.obtenerToken();
    if (!token) return false;
    return this.tokenValido(token);
  }

  private tokenValido(token: string): boolean {
    try {
      const payload = jwtDecode<TokenPayload>(token);
      return payload.exp * 1000 > Date.now();
    } catch {
      return false;
    }
  }
}
