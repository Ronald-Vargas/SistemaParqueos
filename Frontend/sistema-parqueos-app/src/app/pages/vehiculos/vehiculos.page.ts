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
  IonFab,
  IonFabButton,
  IonBadge,
  IonCard,
  IonCardContent,
  IonInput,
  IonSelect,
  IonSelectOption,
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { addOutline, createOutline, trashOutline, closeOutline, saveOutline } from 'ionicons/icons';
import { VehiculoService } from '../../services/vehiculo';
import { ClienteService } from '../../services/cliente';
import { TipoVehiculoService } from '../../services/tipo-vehiculo';
import { TarifaService } from '../../services/tarifa';
import { Vehiculo, VehiculoRequest } from '../../models/vehiculo.model';
import { Cliente } from '../../models/cliente.model';
import { TipoVehiculo } from '../../models/tipo-vehiculo.model';
import { obtenerMensajeError } from '../../interfaces/respuesta.interface';
import { obtenerErroresFormulario } from '../../utils/formulario.util';

const ETIQUETAS_VEHICULO: Record<string, string> = {
  clienteId: 'Cliente',
  tipoVehiculoId: 'Tipo de vehículo',
  placa: 'Placa',
  marca: 'Marca',
  modelo: 'Modelo',
  color: 'Color',
};

@Component({
  selector: 'app-vehiculos',
  templateUrl: './vehiculos.page.html',
  styleUrls: ['./vehiculos.page.scss'],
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
    IonFab,
    IonFabButton,
    IonBadge,
    IonCard,
    IonCardContent,
    IonInput,
    IonSelect,
    IonSelectOption,
  ],
})
export class VehiculosPage implements OnInit {
  vehiculos: Vehiculo[] = [];
  clientes: Cliente[] = [];
  tiposVehiculo: TipoVehiculo[] = [];
  formulario: FormGroup;
  mostrarFormulario = false;
  editandoId: number | null = null;

  constructor(
    private fb: FormBuilder,
    private vehiculoService: VehiculoService,
    private clienteService: ClienteService,
    private tipoVehiculoService: TipoVehiculoService,
    private tarifaService: TarifaService
  ) {
    addIcons({ addOutline, createOutline, trashOutline, closeOutline, saveOutline });

    this.formulario = this.fb.group({
      clienteId: [null, [Validators.required]],
      tipoVehiculoId: [null, [Validators.required]],
      placa: ['', [Validators.required, Validators.maxLength(20)]],
      marca: ['', [Validators.required, Validators.maxLength(100)]],
      modelo: ['', [Validators.maxLength(100)]],
      color: ['', [Validators.maxLength(50)]],
    });
  }

  ngOnInit(): void {
    this.cargarVehiculos();
    this.clienteService.obtenerTodos().subscribe({ next: (r) => (this.clientes = r.datos) });
    this.tipoVehiculoService.obtenerTodos().subscribe({ next: (r) => (this.tiposVehiculo = r.datos) });
  }

  cargarVehiculos(): void {
    this.vehiculoService.obtenerTodos().subscribe({
      next: (respuesta) => (this.vehiculos = respuesta.datos),
    });
  }

  nuevoVehiculo(): void {
    this.editandoId = null;
    this.formulario.reset();
    this.mostrarFormulario = true;
  }

  editarVehiculo(vehiculo: Vehiculo): void {
    this.editandoId = vehiculo.vehiculoId;
    this.formulario.setValue({
      clienteId: vehiculo.clienteId,
      tipoVehiculoId: vehiculo.tipoVehiculoId,
      placa: vehiculo.placa,
      marca: vehiculo.marca,
      modelo: vehiculo.modelo ?? '',
      color: vehiculo.color ?? '',
    });
    this.mostrarFormulario = true;
  }

  cancelar(): void {
    this.mostrarFormulario = false;
    this.editandoId = null;
    this.formulario.reset();
  }

  nuevoTipoVehiculo(): void {
    Swal.fire({
      title: 'Nuevo tipo de vehículo',
      html:
        '<input id="swal-descripcion" class="swal2-input" placeholder="Descripción (ej. Sedán)">' +
        '<input id="swal-monto-hora" type="number" step="0.01" min="0.01" class="swal2-input" placeholder="Tarifa por hora (₡)">',
      showCancelButton: true,
      confirmButtonText: 'Crear',
      cancelButtonText: 'Cancelar',
      focusConfirm: false,
      preConfirm: () => {
        const descripcion = (document.getElementById('swal-descripcion') as HTMLInputElement)?.value?.trim();
        const montoHoraTexto = (document.getElementById('swal-monto-hora') as HTMLInputElement)?.value;
        const montoHora = parseFloat(montoHoraTexto);

        if (!descripcion) {
          Swal.showValidationMessage('La descripción es obligatoria.');
          return false;
        }
        if (!montoHoraTexto || isNaN(montoHora) || montoHora <= 0) {
          Swal.showValidationMessage('La tarifa por hora debe ser mayor a cero.');
          return false;
        }

        return { descripcion, montoHora };
      },
    }).then((resultado) => {
      if (!resultado.isConfirmed || !resultado.value) return;

      const { descripcion, montoHora } = resultado.value;
      this.tipoVehiculoService.crear({ descripcion }).subscribe({
        next: (respuestaTipo) => {
          this.tiposVehiculo.push(respuestaTipo.datos);

          this.tarifaService
            .crear({
              tipoVehiculoId: respuestaTipo.datos.tipoVehiculoId,
              descripcion: `Tarifa ${descripcion}`,
              montoHora,
            })
            .subscribe({
              next: () => {
                Swal.fire({ icon: 'success', title: 'Tipo y tarifa creados', timer: 1500, showConfirmButton: false });
              },
              error: (error) => {
                Swal.fire({
                  icon: 'warning',
                  title: 'Tipo creado, pero la tarifa no se pudo guardar',
                  text: obtenerMensajeError(error, 'No se pudo crear la tarifa.'),
                });
              },
            });
        },
        error: (error) => {
          Swal.fire({ icon: 'error', title: 'Error', text: obtenerMensajeError(error, 'No se pudo crear el tipo de vehículo.') });
        },
      });
    });
  }

  guardar(): void {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      Swal.fire({
        icon: 'warning',
        title: 'Datos incompletos o inválidos',
        text: obtenerErroresFormulario(this.formulario, ETIQUETAS_VEHICULO),
      });
      return;
    }

    const dto: VehiculoRequest = this.formulario.value;
    const operacion = this.editandoId
      ? this.vehiculoService.actualizar(this.editandoId, dto)
      : this.vehiculoService.crear(dto);

    operacion.subscribe({
      next: (respuesta) => {
        Swal.fire({ icon: 'success', title: respuesta.mensaje, timer: 1500, showConfirmButton: false });
        this.cancelar();
        this.cargarVehiculos();
      },
      error: (error) => {
        const mensaje = obtenerMensajeError(error, 'Ocurrió un error al guardar el vehículo.');
        Swal.fire({ icon: 'error', title: 'Error', text: mensaje });
      },
    });
  }

  eliminar(vehiculo: Vehiculo): void {
    Swal.fire({
      icon: 'warning',
      title: '¿Desactivar vehículo?',
      text: vehiculo.placa,
      showCancelButton: true,
      confirmButtonText: 'Sí, desactivar',
      cancelButtonText: 'Cancelar',
    }).then((resultado) => {
      if (resultado.isConfirmed) {
        this.vehiculoService.eliminar(vehiculo.vehiculoId).subscribe({
          next: () => {
            Swal.fire({ icon: 'success', title: 'Vehículo desactivado', timer: 1200, showConfirmButton: false });
            this.cargarVehiculos();
          },
        });
      }
    });
  }
}
