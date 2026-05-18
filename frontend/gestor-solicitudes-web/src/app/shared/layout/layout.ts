import { Component, inject } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { NotificationService } from '../../core/services/notification.service';

@Component({
  selector: 'app-layout',
  imports: [RouterOutlet, RouterLink],
  templateUrl: './layout.html',
  styleUrl: './layout.scss'
})
export class Layout {
  private authService = inject(AuthService);
  private notification = inject(NotificationService);

  user = this.authService.currentUser;

  logout(): void {
    this.authService.logout();
    this.notification.info('Sesión cerrada.');
  }

  isAdmin(): boolean {
    return this.authService.isAdmin();
  }
}