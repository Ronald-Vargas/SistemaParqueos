import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { API_ENDPOINTS } from '../constants/api.constants';
import { Respuesta } from '../interfaces/respuesta.interface';
import { Factura, FacturaRequest } from '../models/factura.model';

@Injectable({
  providedIn: 'root',
})
export class FacturaService {
  private readonly baseUrl = `${environment.apiUrl}/${API_ENDPOINTS.facturas}`;

  constructor(private http: HttpClient) {}

  obtenerTodos(): Observable<Respuesta<Factura[]>> {
    return this.http.get<Respuesta<Factura[]>>(this.baseUrl);
  }

  obtenerPorId(id: number): Observable<Respuesta<Factura>> {
    return this.http.get<Respuesta<Factura>>(`${this.baseUrl}/${id}`);
  }

  actualizar(id: number, dto: FacturaRequest): Observable<Respuesta<Factura>> {
    return this.http.put<Respuesta<Factura>>(`${this.baseUrl}/${id}`, dto);
  }

  eliminar(id: number): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${this.baseUrl}/${id}`);
  }
}
