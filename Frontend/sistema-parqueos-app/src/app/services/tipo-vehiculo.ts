import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { API_ENDPOINTS } from '../constants/api.constants';
import { Respuesta } from '../interfaces/respuesta.interface';
import { TipoVehiculo, TipoVehiculoRequest } from '../models/tipo-vehiculo.model';

@Injectable({
  providedIn: 'root',
})
export class TipoVehiculoService {
  private readonly baseUrl = `${environment.apiUrl}/${API_ENDPOINTS.tiposVehiculo}`;

  constructor(private http: HttpClient) {}

  obtenerTodos(): Observable<Respuesta<TipoVehiculo[]>> {
    return this.http.get<Respuesta<TipoVehiculo[]>>(this.baseUrl);
  }

  obtenerPorId(id: number): Observable<Respuesta<TipoVehiculo>> {
    return this.http.get<Respuesta<TipoVehiculo>>(`${this.baseUrl}/${id}`);
  }

  crear(dto: TipoVehiculoRequest): Observable<Respuesta<TipoVehiculo>> {
    return this.http.post<Respuesta<TipoVehiculo>>(this.baseUrl, dto);
  }

  actualizar(id: number, dto: TipoVehiculoRequest): Observable<Respuesta<TipoVehiculo>> {
    return this.http.put<Respuesta<TipoVehiculo>>(`${this.baseUrl}/${id}`, dto);
  }

  eliminar(id: number): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${this.baseUrl}/${id}`);
  }
}
