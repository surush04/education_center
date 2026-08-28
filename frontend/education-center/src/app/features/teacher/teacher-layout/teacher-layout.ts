import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { UserAccountMenuComponent } from '../../../core/components/user-account-menu/user-account-menu';
import { TranslatePipe } from '../../../core/pipes/translate.pipe';

@Component({
  selector: 'app-teacher-layout',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, RouterOutlet, UserAccountMenuComponent, TranslatePipe],
  templateUrl: './teacher-layout.html',
  styleUrl: './teacher-layout.scss'
})
export class TeacherLayoutComponent {}
