import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { API_ENDPOINTS } from '../constants/api.constants';
import { Respuesta } from '../interfaces/respuesta.interface';
import { Parqueo, ParqueoRequest } from '../models/parqueo.model';

@Injectable({
  providedIn: 'root',
})
export class ParqueoService {
  private readonly baseUrl = `${environment.apiUrl}/${API_ENDPOINTS.parqueos}`;

  constructor(private http: HttpClient) {}

  obtenerTodos(): Observable<Respuesta<Parqueo[]>> {
    return this.http.get<Respuesta<Parqueo[]>>(this.baseUrl);
  }

  obtenerPorId(id: number): Observable<Respuesta<Parqueo>> {
    return this.http.get<Respuesta<Parqueo>>(`${this.baseUrl}/${id}`);
  }

  crear(dto: ParqueoRequest): Observable<Respuesta<Parqueo>> {
    return this.http.post<Respuesta<Parqueo>>(this.baseUrl, dto);
  }

  actualizar(id: number, dto: ParqueoRequest): Observable<Respuesta<Parqueo>> {
    return this.http.put<Respuesta<Parqueo>>(`${this.baseUrl}/${id}`, dto);
  }

  eliminar(id: number): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${this.baseUrl}/${id}`);
  }
}
