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
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { addOutline, createOutline, trashOutline, closeOutline, saveOutline } from 'ionicons/icons';
import { ClienteService } from '../../services/cliente';
import { Cliente, ClienteRequest } from '../../models/cliente.model';
import { obtenerMensajeError } from '../../interfaces/respuesta.interface';
import { obtenerErroresFormulario } from '../../utils/formulario.util';

const ETIQUETAS_CLIENTE: Record<string, string> = {
  nombre: 'Nombre',
  apellidos: 'Apellidos',
  cedula: 'Cédula',
  telefono: 'Teléfono',
  correo: 'Correo',
};

@Component({
  selector: 'app-clientes',
  templateUrl: './clientes.page.html',
  styleUrls: ['./clientes.page.scss'],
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
  ],
})
export class ClientesPage implements OnInit {
  clientes: Cliente[] = [];
  formulario: FormGroup;
  mostrarFormulario = false;
  editandoId: number | null = null;

  constructor(private fb: FormBuilder, private clienteService: ClienteService) {
    addIcons({ addOutline, createOutline, trashOutline, closeOutline, saveOutline });

    this.formulario = this.fb.group({
      nombre: ['', [Validators.required, Validators.maxLength(100)]],
      apellidos: ['', [Validators.required, Validators.maxLength(150)]],
      cedula: ['', [Validators.required, Validators.maxLength(25)]],
      telefono: ['', [Validators.maxLength(25)]],
      correo: ['', [Validators.email, Validators.maxLength(254)]],
    });
  }

  ngOnInit(): void {
    this.cargarClientes();
  }

  cargarClientes(): void {
    this.clienteService.obtenerTodos().subscribe({
      next: (respuesta) => (this.clientes = respuesta.datos),
    });
  }

  nuevoCliente(): void {
    this.editandoId = null;
    this.formulario.reset();
    this.mostrarFormulario = true;
  }

  editarCliente(cliente: Cliente): void {
    this.editandoId = cliente.clienteId;
    this.formulario.setValue({
      nombre: cliente.nombre,
      apellidos: cliente.apellidos,
      cedula: cliente.cedula,
      telefono: cliente.telefono ?? '',
      correo: cliente.correo ?? '',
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
        text: obtenerErroresFormulario(this.formulario, ETIQUETAS_CLIENTE),
      });
      return;
    }

    const dto: ClienteRequest = this.formulario.value;
    const operacion = this.editandoId
      ? this.clienteService.actualizar(this.editandoId, dto)
      : this.clienteService.crear(dto);

    operacion.subscribe({
      next: (respuesta) => {
        Swal.fire({ icon: 'success', title: respuesta.mensaje, timer: 1500, showConfirmButton: false });
        this.cancelar();
        this.cargarClientes();
      },
      error: (error) => {
        const mensaje = obtenerMensajeError(error, 'Ocurrió un error al guardar el cliente.');
        Swal.fire({ icon: 'error', title: 'Error', text: mensaje });
      },
    });
  }

  eliminar(cliente: Cliente): void {
    Swal.fire({
      icon: 'warning',
      title: '¿Desactivar cliente?',
      text: `${cliente.nombre} ${cliente.apellidos}`,
      showCancelButton: true,
      confirmButtonText: 'Sí, desactivar',
      cancelButtonText: 'Cancelar',
    }).then((resultado) => {
      if (resultado.isConfirmed) {
        this.clienteService.eliminar(cliente.clienteId).subscribe({
          next: () => {
            Swal.fire({ icon: 'success', title: 'Cliente desactivado', timer: 1200, showConfirmButton: false });
            this.cargarClientes();
          },
        });
      }
    });
  }
}
