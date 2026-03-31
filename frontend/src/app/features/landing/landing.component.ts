import { CommonModule } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { APP_CONFIG } from '../../core/config/app-config';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-landing',
  imports: [CommonModule, RouterLink],
  templateUrl: './landing.component.html',
  styleUrl: './landing.component.scss'
})
export class LandingComponent {
  private readonly config = inject(APP_CONFIG);
  protected readonly authService = inject(AuthService);

  protected readonly apiUrl = computed(() => this.config.api.baseUrl);

  protected async signIn(): Promise<void> {
    await this.authService.login();
  }
}
