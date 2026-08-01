import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { API_ENDPOINTS } from '../constants/api.constants';
import { Respuesta } from '../interfaces/respuesta.interface';
import { EspacioParqueo, EspacioParqueoRequest } from '../models/espacio-parqueo.model';

@Injectable({
  providedIn: 'root',
})
export class EspacioParqueoService {
  private readonly baseUrl = `${environment.apiUrl}/${API_ENDPOINTS.espaciosParqueo}`;

  constructor(private http: HttpClient) {}

  obtenerTodos(): Observable<Respuesta<EspacioParqueo[]>> {
    return this.http.get<Respuesta<EspacioParqueo[]>>(this.baseUrl);
  }

  obtenerPorId(id: number): Observable<Respuesta<EspacioParqueo>> {
    return this.http.get<Respuesta<EspacioParqueo>>(`${this.baseUrl}/${id}`);
  }

  crear(dto: EspacioParqueoRequest): Observable<Respuesta<EspacioParqueo>> {
    return this.http.post<Respuesta<EspacioParqueo>>(this.baseUrl, dto);
  }

  actualizar(id: number, dto: EspacioParqueoRequest): Observable<Respuesta<EspacioParqueo>> {
    return this.http.put<Respuesta<EspacioParqueo>>(`${this.baseUrl}/${id}`, dto);
  }

  eliminar(id: number): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${this.baseUrl}/${id}`);
  }
}
