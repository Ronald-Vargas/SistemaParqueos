export interface Tarifa {
  tarifaId: number;
  tipoVehiculoId: number;
  tipoVehiculoDescripcion?: string | null;
  descripcion: string;
  montoHora: number;
  activo: boolean;
}

export interface TarifaRequest {
  tipoVehiculoId: number;
  descripcion: string;
  montoHora: number;
}
