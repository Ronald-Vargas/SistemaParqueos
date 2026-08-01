export interface TipoVehiculo {
  tipoVehiculoId: number;
  descripcion: string;
  activo: boolean;
}

export interface TipoVehiculoRequest {
  descripcion: string;
}
