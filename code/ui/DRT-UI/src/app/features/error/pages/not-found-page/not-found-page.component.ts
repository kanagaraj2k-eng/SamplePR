import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

/**
 * Not Found Page Component
 * 404 error page
 */
@Component({
  selector: 'app-not-found-page',
  standalone: true,
  imports: [CommonModule, MatButtonModule, MatIconModule],
  template: `
    <div class="error-container">
      <div class="error-content">
        <mat-icon class="error-icon">error_outline</mat-icon>
        <h1>404</h1>
        <h2>Page Not Found</h2>
        <p>The page you are looking for does not exist.</p>
        <button mat-raised-button color="primary" (click)="goHome()">
          <mat-icon>home</mat-icon>
          Go to Dashboard
        </button>
      </div>
    </div>
  `,
  styles: [`
    .error-container {
      display: flex;
      align-items: center;
      justify-content: center;
      min-height: 100vh;
      background-color: #f5f5f5;
    }
    
    .error-content {
      text-align: center;
      padding: 2rem;
      
      .error-icon {
        font-size: 120px;
        width: 120px;
        height: 120px;
        color: #9e9e9e;
        margin-bottom: 1rem;
      }
      
      h1 {
        font-size: 6rem;
        font-weight: bold;
        color: #424242;
        margin: 0;
      }
      
      h2 {
        font-size: 2rem;
        color: #616161;
        margin: 1rem 0;
      }
      
      p {
        font-size: 1.125rem;
        color: #757575;
        margin-bottom: 2rem;
      }
      
      button mat-icon {
        margin-right: 0.5rem;
      }
    }
  `]
})
export class NotFoundPageComponent {
  constructor(private router: Router) {}
  
  goHome(): void {
    this.router.navigate(['/dashboard']);
  }
}
