import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import Swal from 'sweetalert2';
import {
  IonContent,
  IonHeader,
  IonTitle,
  IonToolbar,
  IonButtons,
  IonMenuButton,
  IonList,
  IonItem,
  IonLabel,
  IonButton,
  IonIcon,
  IonBadge,
  IonCard,
  IonCardContent,
  IonSelect,
  IonSelectOption,
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { logInOutline, exitOutline } from 'ionicons/icons';
import { IngresoService } from '../../services/ingreso';
import { VehiculoService } from '../../services/vehiculo';
import { ParqueoService } from '../../services/parqueo';
import { Ingreso, IngresoRegistrarRequest } from '../../models/ingreso.model';
import { Vehiculo } from '../../models/vehiculo.model';
import { Parqueo } from '../../models/parqueo.model';
import { ESTADO_INGRESO } from '../../constants/estado-ingreso.constants';
import { obtenerMensajeError } from '../../interfaces/respuesta.interface';
import { obtenerErroresFormulario } from '../../utils/formulario.util';

const ETIQUETAS_INGRESO: Record<string, string> = {
  vehiculoId: 'Vehículo',
  parqueoId: 'Parqueo',
};

@Component({
  selector: 'app-ingresos',
  templateUrl: './ingresos.page.html',
  styleUrls: ['./ingresos.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    IonContent,
    IonHeader,
    IonTitle,
    IonToolbar,
    IonButtons,
    IonMenuButton,
    IonList,
    IonItem,
    IonLabel,
    IonButton,
    IonIcon,
    IonBadge,
    IonCard,
    IonCardContent,
    IonSelect,
    IonSelectOption,
  ],
})
export class IngresosPage implements OnInit {
  ingresos: Ingreso[] = [];
  vehiculos: Vehiculo[] = [];
  parqueos: Parqueo[] = [];
  formulario: FormGroup;
  estadoActivo = ESTADO_INGRESO.activo;

  constructor(
    private fb: FormBuilder,
    private ingresoService: IngresoService,
    private vehiculoService: VehiculoService,
    private parqueoService: ParqueoService
  ) {
    addIcons({ logInOutline, exitOutline });

    this.formulario = this.fb.group({
      vehiculoId: [null, [Validators.required]],
      parqueoId: [null, [Validators.required]],
    });
  }

  ngOnInit(): void {
    this.cargarIngresos();
    this.vehiculoService.obtenerTodos().subscribe({ next: (r) => (this.vehiculos = r.datos) });
    this.parqueoService.obtenerTodos().subscribe({ next: (r) => (this.parqueos = r.datos) });
  }

  cargarIngresos(): void {
    this.ingresoService.obtenerTodos().subscribe({
      next: (respuesta) => (this.ingresos = respuesta.datos),
    });
  }

  registrarIngreso(): void {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      Swal.fire({
        icon: 'warning',
        title: 'Datos incompletos o inválidos',
        text: obtenerErroresFormulario(this.formulario, ETIQUETAS_INGRESO),
      });
      return;
    }

    const dto: IngresoRegistrarRequest = this.formulario.value;
    this.ingresoService.registrarIngreso(dto).subscribe({
      next: (respuesta) => {
        Swal.fire({ icon: 'success', title: respuesta.mensaje, timer: 1500, showConfirmButton: false });
        this.formulario.reset();
        this.cargarIngresos();
      },
      error: (error) => {
        const mensaje = obtenerMensajeError(error, 'No hay espacios disponibles en este parqueo.');
        Swal.fire({ icon: 'error', title: 'No se pudo registrar el ingreso', text: mensaje });
      },
    });
  }

  registrarSalida(ingreso: Ingreso): void {
    Swal.fire({
      icon: 'question',
      title: '¿Registrar salida?',
      text: `Vehículo ${ingreso.placa}`,
      showCancelButton: true,
      confirmButtonText: 'Sí, registrar salida',
      cancelButtonText: 'Cancelar',
    }).then((resultado) => {
      if (!resultado.isConfirmed) return;

      this.ingresoService.registrarSalida(ingreso.ingresoId).subscribe({
        next: (respuesta) => {
          const factura = respuesta.datos;
          Swal.fire({
            icon: 'success',
            title: 'Salida registrada',
            html: `Horas cobradas: <strong>${factura.horasCobradas}</strong><br>Monto total: <strong>₡ ${factura.montoTotal.toFixed(2)}</strong>`,
          });
          this.cargarIngresos();
        },
        error: (error) => {
          Swal.fire({ icon: 'error', title: 'Error', text: obtenerMensajeError(error, 'No se pudo registrar la salida.') });
        },
      });
    });
  }
}
