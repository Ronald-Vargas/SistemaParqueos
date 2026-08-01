import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs';
import {
  IonApp,
  IonRouterOutlet,
  IonSplitPane,
  IonMenu,
  IonHeader,
  IonToolbar,
  IonTitle,
  IonContent,
  IonList,
  IonItem,
  IonIcon,
  IonLabel,
  IonMenuToggle,
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import {
  speedometerOutline,
  peopleOutline,
  carSportOutline,
  businessOutline,
  logInOutline,
  receiptOutline,
  logOutOutline,
} from 'ionicons/icons';
import { AuthService } from './services/auth';

interface OpcionMenu {
  titulo: string;
  url: string;
  icono: string;
}

@Component({
  selector: 'app-root',
  templateUrl: 'app.component.html',
  imports: [
    CommonModule,
    RouterLink,
    RouterLinkActive,
    IonApp,
    IonRouterOutlet,
    IonSplitPane,
    IonMenu,
    IonHeader,
    IonToolbar,
    IonTitle,
    IonContent,
    IonList,
    IonItem,
    IonIcon,
    IonLabel,
    IonMenuToggle,
  ],
})
export class AppComponent {
  mostrarMenu = false;

  opcionesMenu: OpcionMenu[] = [
    { titulo: 'Dashboard', url: '/dashboard', icono: 'speedometer-outline' },
    { titulo: 'Clientes', url: '/clientes', icono: 'people-outline' },
    { titulo: 'Vehículos', url: '/vehiculos', icono: 'car-sport-outline' },
    { titulo: 'Parqueos', url: '/parqueos', icono: 'business-outline' },
    { titulo: 'Ingresos', url: '/ingresos', icono: 'log-in-outline' },
    { titulo: 'Facturas', url: '/facturas', icono: 'receipt-outline' },
  ];

  constructor(private router: Router, private authService: AuthService) {
    addIcons({
      speedometerOutline,
      peopleOutline,
      carSportOutline,
      businessOutline,
      logInOutline,
      receiptOutline,
      logOutOutline,
    });

    this.router.events.pipe(filter((evento) => evento instanceof NavigationEnd)).subscribe((evento) => {
      const url = (evento as NavigationEnd).urlAfterRedirects;
      this.mostrarMenu = !url.startsWith('/login');
    });
  }

  async cerrarSesion(): Promise<void> {
    await this.authService.logout();
    await this.router.navigate(['/login']);
  }
}
