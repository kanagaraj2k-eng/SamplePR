import { Component, Output, EventEmitter, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { debounceTime, Subject } from 'rxjs';

export interface FilterOption {
  label: string;
  value: string;
}

export interface SearchFilterEvent {
  searchTerm: string;
  filterValue?: string;
}

/**
 * Search Filter Bar Component
 * Reusable search and filter component
 */
@Component({
  selector: 'app-search-filter-bar',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatSelectModule
  ],
  templateUrl: './search-filter-bar.component.html',
  styleUrls: ['./search-filter-bar.component.scss']
})
export class SearchFilterBarComponent {
  @Input() placeholder: string = 'Search...';
  @Input() showFilter: boolean = false;
  @Input() filterLabel: string = 'Filter';
  @Input() filterOptions: FilterOption[] = [];
  @Input() debounceTime: number = 300;
  
  @Output() search = new EventEmitter<SearchFilterEvent>();
  @Output() clear = new EventEmitter<void>();
  
  searchTerm: string = '';
  filterValue: string = '';
  
  private searchSubject = new Subject<string>();
  
  ngOnInit(): void {
    this.searchSubject
      .pipe(debounceTime(this.debounceTime))
      .subscribe(() => this.emitSearch());
  }
  
  onSearchChange(): void {
    this.searchSubject.next(this.searchTerm);
  }
  
  onFilterChange(): void {
    this.emitSearch();
  }
  
  onClear(): void {
    this.searchTerm = '';
    this.filterValue = '';
    this.clear.emit();
    this.emitSearch();
  }
  
  private emitSearch(): void {
    this.search.emit({
      searchTerm: this.searchTerm,
      filterValue: this.filterValue
    });
  }
  
  ngOnDestroy(): void {
    this.searchSubject.complete();
  }
}
