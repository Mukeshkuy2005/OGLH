// src/app/features/school/dashboard/dashboard.component.ts
import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { Observable, startWith } from 'rxjs';
import { DashboardService, DashboardStats, Student, SyncLog } from './dashboard.service';

@Component({
  selector: 'school-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss'],
})
export class DashboardComponent implements OnInit {
  private dashboardService = inject(DashboardService);

  // Reactive state management
  stats$!: Observable<DashboardStats>;
  topStudents$!: Observable<Student[]>;
  pendingSyncs$!: Observable<SyncLog[]>;

  isSyncing = false;
  query = '';

  ngOnInit(): void {
    this.load();
  }

  load() {
    // We use a refresh strategy that preserves the current view until new data arrives
    this.stats$ = this.dashboardService.getStats().pipe(
      startWith(this.getMockStats())
    );
    
    this.topStudents$ = this.dashboardService.getTopStudents().pipe(
      startWith(this.getMockStudents())
    );

    this.pendingSyncs$ = this.dashboardService.getPendingSyncs().pipe(
      startWith(this.getMockSyncs())
    );
  }

  private getMockStats(): DashboardStats {
    return { totalStudents: 1240, totalTeachers: 48, totalClasses: 32, pendingSyncs: 5 };
  }

  private getMockStudents(): Student[] {
    return [
      { id: '1', name: 'Arjun Mehta', className: 'Class 10-A', score: 98 },
      { id: '2', name: 'Sriya Reddy', className: 'Class 9-C', score: 95 },
      { id: '3', name: 'Rahul Varma', className: 'Class 10-B', score: 92 },
      { id: '4', name: 'Priya Das', className: 'Class 8-A', score: 89 },
      { id: '5', name: 'Amit Kumar', className: 'Class 11-B', score: 87 }
    ];
  }

  private getMockSyncs(): SyncLog[] {
    return [
      { deviceId: 'TAB-4029', user: 'Teacher Sneha', lastAttempt: '10 mins ago' },
      { deviceId: 'TAB-1102', user: 'Teacher Ravi', lastAttempt: '1 hour ago' },
      { deviceId: 'TAB-8821', user: 'Teacher Anita', lastAttempt: '3 hours ago' }
    ];
  }

  onSyncNow() {
    this.isSyncing = true;
    
    // Smooth transition simulation for better UX
    this.dashboardService.triggerSync().subscribe({
      next: () => {
        setTimeout(() => {
          this.load();
          this.isSyncing = false;
          // In a real app, the backend would now return 0 pending syncs
        }, 1500);
      },
      error: (err) => {
        this.isSyncing = false;
        console.error('Sync failed', err);
      },
    });
  }
}
