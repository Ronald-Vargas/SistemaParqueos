import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { API_ENDPOINTS } from '../constants/api.constants';
import { Respuesta } from '../interfaces/respuesta.interface';
import { Cliente, ClienteRequest } from '../models/cliente.model';

@Injectable({
  providedIn: 'root',
})
export class ClienteService {
  private readonly baseUrl = `${environment.apiUrl}/${API_ENDPOINTS.clientes}`;

  constructor(private http: HttpClient) {}

  obtenerTodos(): Observable<Respuesta<Cliente[]>> {
    return this.http.get<Respuesta<Cliente[]>>(this.baseUrl);
  }

  obtenerPorId(id: number): Observable<Respuesta<Cliente>> {
    return this.http.get<Respuesta<Cliente>>(`${this.baseUrl}/${id}`);
  }

  crear(dto: ClienteRequest): Observable<Respuesta<Cliente>> {
    return this.http.post<Respuesta<Cliente>>(this.baseUrl, dto);
  }

  actualizar(id: number, dto: ClienteRequest): Observable<Respuesta<Cliente>> {
    return this.http.put<Respuesta<Cliente>>(`${this.baseUrl}/${id}`, dto);
  }

  eliminar(id: number): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${this.baseUrl}/${id}`);
  }
}
