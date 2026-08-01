import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { API_ENDPOINTS } from '../constants/api.constants';
import { Respuesta } from '../interfaces/respuesta.interface';
import { Ingreso, IngresoRegistrarRequest } from '../models/ingreso.model';
import { Factura } from '../models/factura.model';

@Injectable({
  providedIn: 'root',
})
export class IngresoService {
  private readonly baseUrl = `${environment.apiUrl}/${API_ENDPOINTS.ingresos}`;

  constructor(private http: HttpClient) {}

  obtenerTodos(): Observable<Respuesta<Ingreso[]>> {
    return this.http.get<Respuesta<Ingreso[]>>(this.baseUrl);
  }

  obtenerPorId(id: number): Observable<Respuesta<Ingreso>> {
    return this.http.get<Respuesta<Ingreso>>(`${this.baseUrl}/${id}`);
  }

  registrarIngreso(dto: IngresoRegistrarRequest): Observable<Respuesta<Ingreso>> {
    return this.http.post<Respuesta<Ingreso>>(this.baseUrl, dto);
  }

  registrarSalida(id: number): Observable<Respuesta<Factura>> {
    return this.http.put<Respuesta<Factura>>(`${this.baseUrl}/${id}/salida`, {});
  }
}
