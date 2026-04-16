import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

export type StatusType = 'active' | 'inactive' | 'pending' | 'approved' | 'rejected' | 'success' | 'error' | 'warning' | 'info';

/**
 * Status Chip Component
 * Reusable status badge/chip component with predefined color schemes
 */
@Component({
  selector: 'app-status-chip',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './status-chip.component.html',
  styleUrls: ['./status-chip.component.scss']
})
export class StatusChipComponent {
  @Input() status: StatusType = 'active';
  @Input() label?: string;
  
  get displayLabel(): string {
    return this.label || this.status.toUpperCase();
  }
  
  get chipClass(): string {
    return `status-chip status-${this.status}`;
  }
}
