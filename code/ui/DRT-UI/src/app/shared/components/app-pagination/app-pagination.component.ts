import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';

export interface PaginationConfig {
  pageIndex: number;
  pageSize: number;
  totalItems: number;
  pageSizeOptions?: number[];
}

/**
 * App Pagination Component
 * Reusable pagination component with Material Design
 */
@Component({
  selector: 'app-pagination',
  standalone: true,
  imports: [CommonModule, MatPaginatorModule],
  templateUrl: './app-pagination.component.html',
  styleUrls: ['./app-pagination.component.scss']
})
export class AppPaginationComponent {
  @Input() pageIndex: number = 0;
  @Input() pageSize: number = 10;
  @Input() totalItems: number = 0;
  @Input() pageSizeOptions: number[] = [5, 10, 25, 50, 100];
  @Input() showFirstLastButtons: boolean = true;
  
  @Output() pageChange = new EventEmitter<PageEvent>();
  
  onPageChange(event: PageEvent): void {
    this.pageChange.emit(event);
  }
}
