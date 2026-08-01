import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import Swal from 'sweetalert2';
import {
  IonContent,
  IonHeader,
  IonTitle,
  IonToolbar,
  IonItem,
  IonLabel,
  IonInput,
  IonButton,
  IonIcon,
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { personOutline, lockClosedOutline } from 'ionicons/icons';
import { AuthService } from '../../services/auth';
import { obtenerMensajeError } from '../../interfaces/respuesta.interface';
import { obtenerErroresFormulario } from '../../utils/formulario.util';

const ETIQUETAS_LOGIN: Record<string, string> = {
  usuario: 'Usuario',
  password: 'Contraseña',
};

@Component({
  selector: 'app-login',
  templateUrl: './login.page.html',
  styleUrls: ['./login.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    IonContent,
    IonHeader,
    IonTitle,
    IonToolbar,
    IonItem,
    IonLabel,
    IonInput,
    IonButton,
    IonIcon,
  ],
})
export class LoginPage {
  formulario: FormGroup;
  cargando = false;

  constructor(private fb: FormBuilder, private authService: AuthService, private router: Router) {
    addIcons({ personOutline, lockClosedOutline });

    this.formulario = this.fb.group({
      usuario: ['', [Validators.required]],
      password: ['', [Validators.required]],
    });
  }

  get f() {
    return this.formulario.controls;
  }

  iniciarSesion(): void {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      Swal.fire({
        icon: 'warning',
        title: 'Datos incompletos',
        text: obtenerErroresFormulario(this.formulario, ETIQUETAS_LOGIN),
      });
      return;
    }

    this.cargando = true;
    this.authService.login(this.formulario.value).subscribe({
      next: () => {
        this.cargando = false;
        this.router.navigate(['/dashboard']);
      },
      error: (error) => {
        this.cargando = false;
        const mensaje = obtenerMensajeError(error, 'Usuario o contraseña incorrectos.');
        Swal.fire({ icon: 'error', title: 'Error de acceso', text: mensaje });
      },
    });
  }
}
