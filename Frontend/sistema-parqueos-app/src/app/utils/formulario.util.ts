import { FormGroup } from '@angular/forms';

export function obtenerErroresFormulario(formulario: FormGroup, etiquetas: Record<string, string>): string {
  const mensajes: string[] = [];

  Object.keys(formulario.controls).forEach((campo) => {
    const control = formulario.get(campo);
    if (!control || !control.invalid) return;

    const etiqueta = etiquetas[campo] ?? campo;
    if (control.errors?.['required']) {
      mensajes.push(`${etiqueta}: es obligatorio.`);
    } else if (control.errors?.['email']) {
      mensajes.push(`${etiqueta}: no tiene un formato válido.`);
    } else if (control.errors?.['maxlength']) {
      mensajes.push(`${etiqueta}: excede la longitud máxima permitida.`);
    } else if (control.errors?.['min']) {
      mensajes.push(`${etiqueta}: debe ser mayor al mínimo permitido.`);
    } else {
      mensajes.push(`${etiqueta}: no es válido.`);
    }
  });

  return mensajes.length ? mensajes.join('\n') : 'Revisa los datos ingresados.';
}
