export interface EspacioParqueo {
  espacioId: number;
  parqueoId: number;
  nombreParqueo?: string | null;
  numeroEspacio: string;
  disponible: boolean;
  activo: boolean;
}

export interface EspacioParqueoRequest {
  parqueoId: number;
  numeroEspacio: string;
}
