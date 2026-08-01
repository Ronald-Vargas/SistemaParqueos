import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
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
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { trashOutline } from 'ionicons/icons';
import { FacturaService } from '../../services/factura';
import { Factura } from '../../models/factura.model';
import { MonedaCrcPipe } from '../../pipes/moneda-crc.pipe';

@Component({
  selector: 'app-facturas',
  templateUrl: './facturas.page.html',
  styleUrls: ['./facturas.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    MonedaCrcPipe,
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
  ],
})
export class FacturasPage implements OnInit {
  facturas: Factura[] = [];

  constructor(private facturaService: FacturaService) {
    addIcons({ trashOutline });
  }

  ngOnInit(): void {
    this.cargarFacturas();
  }

  cargarFacturas(): void {
    this.facturaService.obtenerTodos().subscribe({
      next: (respuesta) => (this.facturas = respuesta.datos),
    });
  }

  eliminar(factura: Factura): void {
    Swal.fire({
      icon: 'warning',
      title: '¿Eliminar factura?',
      text: `Factura #${factura.facturaId} — ${factura.placa}`,
      showCancelButton: true,
      confirmButtonText: 'Sí, eliminar',
      cancelButtonText: 'Cancelar',
    }).then((resultado) => {
      if (resultado.isConfirmed) {
        this.facturaService.eliminar(factura.facturaId).subscribe({
          next: () => {
            Swal.fire({ icon: 'success', title: 'Factura eliminada', timer: 1200, showConfirmButton: false });
            this.cargarFacturas();
          },
        });
      }
    });
  }
}
