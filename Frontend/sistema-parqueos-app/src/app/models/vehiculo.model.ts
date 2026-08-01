export interface Vehiculo {
  vehiculoId: number;
  clienteId: number;
  clienteNombre?: string | null;
  tipoVehiculoId: number;
  tipoVehiculoDescripcion?: string | null;
  placa: string;
  marca: string;
  modelo?: string | null;
  color?: string | null;
  activo: boolean;
}

export interface VehiculoRequest {
  clienteId: number;
  tipoVehiculoId: number;
  placa: string;
  marca: string;
  modelo?: string | null;
  color?: string | null;
}
