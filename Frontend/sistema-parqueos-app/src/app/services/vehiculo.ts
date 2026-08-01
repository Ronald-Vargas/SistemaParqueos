import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { API_ENDPOINTS } from '../constants/api.constants';
import { Respuesta } from '../interfaces/respuesta.interface';
import { Vehiculo, VehiculoRequest } from '../models/vehiculo.model';

@Injectable({
  providedIn: 'root',
})
export class VehiculoService {
  private readonly baseUrl = `${environment.apiUrl}/${API_ENDPOINTS.vehiculos}`;

  constructor(private http: HttpClient) {}

  obtenerTodos(): Observable<Respuesta<Vehiculo[]>> {
    return this.http.get<Respuesta<Vehiculo[]>>(this.baseUrl);
  }

  obtenerPorId(id: number): Observable<Respuesta<Vehiculo>> {
    return this.http.get<Respuesta<Vehiculo>>(`${this.baseUrl}/${id}`);
  }

  crear(dto: VehiculoRequest): Observable<Respuesta<Vehiculo>> {
    return this.http.post<Respuesta<Vehiculo>>(this.baseUrl, dto);
  }

  actualizar(id: number, dto: VehiculoRequest): Observable<Respuesta<Vehiculo>> {
    return this.http.put<Respuesta<Vehiculo>>(`${this.baseUrl}/${id}`, dto);
  }

  eliminar(id: number): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${this.baseUrl}/${id}`);
  }
}
