import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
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
  IonFab,
  IonFabButton,
  IonBadge,
  IonCard,
  IonCardHeader,
  IonCardTitle,
  IonCardContent,
  IonInput,
  IonChip,
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import {
  addOutline,
  createOutline,
  trashOutline,
  closeOutline,
  saveOutline,
  chevronDownOutline,
  chevronUpOutline,
} from 'ionicons/icons';
import { ParqueoService } from '../../services/parqueo';
import { EspacioParqueoService } from '../../services/espacio-parqueo';
import { Parqueo, ParqueoRequest } from '../../models/parqueo.model';
import { EspacioParqueo } from '../../models/espacio-parqueo.model';
import { obtenerMensajeError } from '../../interfaces/respuesta.interface';
import { obtenerErroresFormulario } from '../../utils/formulario.util';

const ETIQUETAS_PARQUEO: Record<string, string> = {
  nombreParqueo: 'Nombre del parqueo',
  direccion: 'Dirección',
  telefono: 'Teléfono',
  capacidadTotal: 'Capacidad total',
};

@Component({
  selector: 'app-parqueos',
  templateUrl: './parqueos.page.html',
  styleUrls: ['./parqueos.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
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
    IonFab,
    IonFabButton,
    IonBadge,
    IonCard,
    IonCardHeader,
    IonCardTitle,
    IonCardContent,
    IonInput,
    IonChip,
  ],
})
export class ParqueosPage implements OnInit {
  parqueos: Parqueo[] = [];
  formulario: FormGroup;
  mostrarFormulario = false;
  editandoId: number | null = null;

  parqueoExpandidoId: number | null = null;
  espacios: EspacioParqueo[] = [];
  nuevoNumeroEspacio = '';

  constructor(
    private fb: FormBuilder,
    private parqueoService: ParqueoService,
    private espacioService: EspacioParqueoService
  ) {
    addIcons({ addOutline, createOutline, trashOutline, closeOutline, saveOutline, chevronDownOutline, chevronUpOutline });

    this.formulario = this.fb.group({
      nombreParqueo: ['', [Validators.required, Validators.maxLength(150)]],
      direccion: ['', [Validators.required, Validators.maxLength(250)]],
      telefono: ['', [Validators.maxLength(25)]],
      capacidadTotal: [1, [Validators.required, Validators.min(1)]],
    });
  }

  ngOnInit(): void {
    this.cargarParqueos();
  }

  cargarParqueos(): void {
    this.parqueoService.obtenerTodos().subscribe({
      next: (respuesta) => (this.parqueos = respuesta.datos),
    });
  }

  nuevoParqueo(): void {
    this.editandoId = null;
    this.formulario.reset({ capacidadTotal: 1 });
    this.mostrarFormulario = true;
  }

  editarParqueo(parqueo: Parqueo): void {
    this.editandoId = parqueo.parqueoId;
    this.formulario.setValue({
      nombreParqueo: parqueo.nombreParqueo,
      direccion: parqueo.direccion,
      telefono: parqueo.telefono ?? '',
      capacidadTotal: parqueo.capacidadTotal,
    });
    this.mostrarFormulario = true;
  }

  cancelar(): void {
    this.mostrarFormulario = false;
    this.editandoId = null;
    this.formulario.reset();
  }

  guardar(): void {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      Swal.fire({
        icon: 'warning',
        title: 'Datos incompletos o inválidos',
        text: obtenerErroresFormulario(this.formulario, ETIQUETAS_PARQUEO),
      });
      return;
    }

    const dto: ParqueoRequest = this.formulario.value;
    const operacion = this.editandoId
      ? this.parqueoService.actualizar(this.editandoId, dto)
      : this.parqueoService.crear(dto);

    operacion.subscribe({
      next: (respuesta) => {
        Swal.fire({ icon: 'success', title: respuesta.mensaje, timer: 1500, showConfirmButton: false });
        this.cancelar();
        this.cargarParqueos();
      },
      error: (error) => {
        const mensaje = obtenerMensajeError(error, 'Ocurrió un error al guardar el parqueo.');
        Swal.fire({ icon: 'error', title: 'Error', text: mensaje });
      },
    });
  }

  eliminar(parqueo: Parqueo): void {
    Swal.fire({
      icon: 'warning',
      title: '¿Desactivar parqueo?',
      text: parqueo.nombreParqueo,
      showCancelButton: true,
      confirmButtonText: 'Sí, desactivar',
      cancelButtonText: 'Cancelar',
    }).then((resultado) => {
      if (resultado.isConfirmed) {
        this.parqueoService.eliminar(parqueo.parqueoId).subscribe({
          next: () => {
            Swal.fire({ icon: 'success', title: 'Parqueo desactivado', timer: 1200, showConfirmButton: false });
            this.cargarParqueos();
          },
        });
      }
    });
  }

  toggleEspacios(parqueo: Parqueo): void {
    if (this.parqueoExpandidoId === parqueo.parqueoId) {
      this.parqueoExpandidoId = null;
      this.espacios = [];
      return;
    }

    this.parqueoExpandidoId = parqueo.parqueoId;
    this.cargarEspacios(parqueo.parqueoId);
  }

  cargarEspacios(parqueoId: number): void {
    this.espacioService.obtenerTodos().subscribe({
      next: (respuesta) => {
        this.espacios = respuesta.datos.filter((e) => e.parqueoId === parqueoId);
      },
    });
  }

  agregarEspacio(parqueoId: number): void {
    if (!this.nuevoNumeroEspacio.trim()) return;

    this.espacioService.crear({ parqueoId, numeroEspacio: this.nuevoNumeroEspacio.trim() }).subscribe({
      next: () => {
        this.nuevoNumeroEspacio = '';
        this.cargarEspacios(parqueoId);
        this.cargarParqueos();
      },
      error: (error) => {
        Swal.fire({ icon: 'error', title: 'Error', text: obtenerMensajeError(error, 'No se pudo crear el espacio.') });
      },
    });
  }

  eliminarEspacio(espacio: EspacioParqueo): void {
    Swal.fire({
      icon: 'warning',
      title: '¿Desactivar espacio?',
      text: espacio.numeroEspacio,
      showCancelButton: true,
      confirmButtonText: 'Sí, desactivar',
      cancelButtonText: 'Cancelar',
    }).then((resultado) => {
      if (!resultado.isConfirmed) return;

      this.espacioService.eliminar(espacio.espacioId).subscribe({
        next: () => {
          this.cargarEspacios(espacio.parqueoId);
          this.cargarParqueos();
        },
        error: (error) => {
          Swal.fire({ icon: 'error', title: 'Error', text: obtenerMensajeError(error, 'No se pudo desactivar el espacio.') });
        },
      });
    });
  }
}
