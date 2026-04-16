import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { StorageService } from '../../../core/services/storage.service';

/**
 * App Header Component
 * Reusable header/navbar component with logo, navigation, and user menu
 */
@Component({
  selector: 'app-header',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatMenuModule
  ],
  templateUrl: './app-header.component.html',
  styleUrls: ['./app-header.component.scss']
})
export class AppHeaderComponent {
  @Input() title: string = 'Application';
  @Input() showUserMenu: boolean = true;
  
  userName: string = 'User';
  userEmail: string = 'user@example.com';
  
  constructor(
    private router: Router,
    private storageService: StorageService
  ) {
    this.loadUserData();
  }
  
  private loadUserData(): void {
    const userData = this.storageService.getUserData();
    if (userData) {
      this.userName = userData.name || 'User';
      this.userEmail = userData.email || 'user@example.com';
    }
  }
  
  onProfile(): void {
    this.router.navigate(['/profile']);
  }
  
  onSettings(): void {
    this.router.navigate(['/settings']);
  }
  
  onLogout(): void {
    this.storageService.clearAll();
    this.router.navigate(['/login']);
  }
}
