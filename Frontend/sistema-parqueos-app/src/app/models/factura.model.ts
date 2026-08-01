export interface Factura {
  facturaId: number;
  ingresoId: number;
  placa?: string | null;
  clienteNombre?: string | null;
  fechaFactura: string;
  horasCobradas: number;
  montoTotal: number;
}

export interface FacturaRequest {
  ingresoId: number;
  horasCobradas: number;
  montoTotal: number;
}
