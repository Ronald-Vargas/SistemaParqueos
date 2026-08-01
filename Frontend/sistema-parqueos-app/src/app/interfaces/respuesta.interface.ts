export interface Respuesta<T> {
  exitoso: boolean;
  mensaje: string;
  datos: T;
  errores: string[];
}

export function obtenerMensajeError(error: unknown, mensajePorDefecto: string): string {
  const respuesta = (error as { error?: Respuesta<unknown> })?.error;
  const mensaje = respuesta?.mensaje ?? mensajePorDefecto;
  const detalles = respuesta?.errores?.length ? '\n' + respuesta.errores.join('\n') : '';
  return mensaje + detalles;
}
