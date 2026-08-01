export interface Ingreso {
  ingresoId: number;
  vehiculoId: number;
  placa?: string | null;
  espacioId: number;
  numeroEspacio?: string | null;
  parqueoId: number;
  nombreParqueo?: string | null;
  fechaIngreso: string;
  fechaSalida?: string | null;
  estado: string;
}

export interface IngresoRegistrarRequest {
  vehiculoId: number;
  parqueoId: number;
}
