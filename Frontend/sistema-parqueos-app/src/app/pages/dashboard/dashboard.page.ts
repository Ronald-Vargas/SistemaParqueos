import { AfterViewInit, Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  IonContent,
  IonHeader,
  IonTitle,
  IonToolbar,
  IonGrid,
  IonRow,
  IonCol,
  IonCard,
  IonCardHeader,
  IonCardTitle,
  IonCardContent,
  IonIcon,
  IonRefresher,
  IonRefresherContent,
  IonButtons,
  IonMenuButton,
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { carOutline, businessOutline, cashOutline, calendarOutline } from 'ionicons/icons';
import { Chart, registerables } from 'chart.js';
import { DashboardService } from '../../services/dashboard';
import { DashboardResumen } from '../../models/dashboard.model';
import { MonedaCrcPipe } from '../../pipes/moneda-crc.pipe';

Chart.register(...registerables);

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.page.html',
  styleUrls: ['./dashboard.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    MonedaCrcPipe,
    IonContent,
    IonHeader,
    IonTitle,
    IonToolbar,
    IonGrid,
    IonRow,
    IonCol,
    IonCard,
    IonCardHeader,
    IonCardTitle,
    IonCardContent,
    IonIcon,
    IonRefresher,
    IonRefresherContent,
    IonButtons,
    IonMenuButton,
  ],
})
export class DashboardPage implements OnInit, AfterViewInit {
  @ViewChild('graficoFacturacion') graficoRef!: ElementRef<HTMLCanvasElement>;

  resumen: DashboardResumen = {
    vehiculosIngresadosHoy: 0,
    espaciosDisponibles: 0,
    facturacionDiaria: 0,
    facturacionMensual: 0,
  };

  private grafico?: Chart;

  constructor(private dashboardService: DashboardService) {
    addIcons({ carOutline, businessOutline, cashOutline, calendarOutline });
  }

  ngOnInit(): void {
    this.cargarResumen();
  }

  ngAfterViewInit(): void {
    this.dibujarGrafico();
  }

  cargarResumen(evento?: CustomEvent): void {
    this.dashboardService.obtenerResumen().subscribe({
      next: (respuesta) => {
        this.resumen = respuesta.datos;
        this.dibujarGrafico();
        (evento?.target as unknown as { complete: () => void })?.complete?.();
      },
      error: () => {
        (evento?.target as unknown as { complete: () => void })?.complete?.();
      },
    });
  }

  private dibujarGrafico(): void {
    if (!this.graficoRef) return;

    if (this.grafico) {
      this.grafico.destroy();
    }

    this.grafico = new Chart(this.graficoRef.nativeElement, {
      type: 'bar',
      data: {
        labels: ['Facturación diaria', 'Facturación mensual'],
        datasets: [
          {
            label: 'Monto (₡)',
            data: [this.resumen.facturacionDiaria, this.resumen.facturacionMensual],
            backgroundColor: ['#3880ff', '#2dd36f'],
          },
        ],
      },
      options: {
        responsive: true,
        plugins: { legend: { display: false } },
      },
    });
  }
}
