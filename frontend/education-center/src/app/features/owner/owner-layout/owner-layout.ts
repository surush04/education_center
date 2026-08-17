import { Component, inject } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-owner-layout',
  standalone: true,
  imports: [RouterLink, RouterOutlet],
  templateUrl: './owner-layout.html',
  styleUrl: './owner-layout.scss'
})
export class OwnerLayoutComponent {
  private readonly auth = inject(AuthService);
  user = this.auth.currentUser;
  logout = () => this.auth.logout();
}
