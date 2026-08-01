import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { API_ENDPOINTS } from '../constants/api.constants';
import { Respuesta } from '../interfaces/respuesta.interface';
import { Tarifa, TarifaRequest } from '../models/tarifa.model';

@Injectable({
  providedIn: 'root',
})
export class TarifaService {
  private readonly baseUrl = `${environment.apiUrl}/${API_ENDPOINTS.tarifas}`;

  constructor(private http: HttpClient) {}

  obtenerTodos(): Observable<Respuesta<Tarifa[]>> {
    return this.http.get<Respuesta<Tarifa[]>>(this.baseUrl);
  }

  obtenerPorId(id: number): Observable<Respuesta<Tarifa>> {
    return this.http.get<Respuesta<Tarifa>>(`${this.baseUrl}/${id}`);
  }

  crear(dto: TarifaRequest): Observable<Respuesta<Tarifa>> {
    return this.http.post<Respuesta<Tarifa>>(this.baseUrl, dto);
  }

  actualizar(id: number, dto: TarifaRequest): Observable<Respuesta<Tarifa>> {
    return this.http.put<Respuesta<Tarifa>>(`${this.baseUrl}/${id}`, dto);
  }

  eliminar(id: number): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${this.baseUrl}/${id}`);
  }
}
