// src/app/features/school/dashboard/dashboard.component.ts
import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { Observable, startWith } from 'rxjs';
import { DashboardService, DashboardStats, Student, SyncLog } from './dashboard.service';
import { SchoolsService } from '../../../core/api/schools.service';

@Component({
  selector: 'school-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss'],
})
export class DashboardComponent implements OnInit {
  private dashboardService = inject(DashboardService);
  private schoolsService = inject(SchoolsService);

  schoolName = 'OGLH Admin';

  // Observables exposed to template
  stats$!: Observable<DashboardStats>;
  topStudents$!: Observable<Student[]>;
  pendingSyncs$!: Observable<SyncLog[]>;

  // search input
  query = '';

  ngOnInit(): void {
    this.load();
    this.schoolsService.schoolName$.subscribe(name => this.schoolName = name);
  }

  load() {
    // Attempt to load from service, but provide immediate mock data for a "wow" first impression
    const mockStats: DashboardStats = {
      totalStudents: 1240,
      totalTeachers: 48,
      totalClasses: 32,
      pendingSyncs: 5
    };

    const mockStudents: Student[] = [
      { id: '1', name: 'Arjun Mehta', className: 'Class 10-A', score: 98 },
      { id: '2', name: 'Sriya Reddy', className: 'Class 9-C', score: 95 },
      { id: '3', name: 'Rahul Varma', className: 'Class 10-B', score: 92 },
      { id: '4', name: 'Priya Das', className: 'Class 8-A', score: 89 },
      { id: '5', name: 'Amit Kumar', className: 'Class 11-B', score: 87 }
    ];

    const mockSyncs: SyncLog[] = [
      { deviceId: 'TAB-4029', user: 'Teacher Sneha', lastAttempt: '10 mins ago' },
      { deviceId: 'TAB-1102', user: 'Teacher Ravi', lastAttempt: '1 hour ago' },
      { deviceId: 'TAB-8821', user: 'Teacher Anita', lastAttempt: '3 hours ago' }
    ];

    // Initialize with mock data, then try to fetch real data
    this.stats$ = this.dashboardService.getStats().pipe(startWith(mockStats));
    this.topStudents$ = this.dashboardService.getTopStudents().pipe(startWith(mockStudents));
    this.pendingSyncs$ = this.dashboardService.getPendingSyncs().pipe(startWith(mockSyncs));
  }

  onSyncNow() {
    this.dashboardService.triggerSync().subscribe({
      next: () => {
        // Reload data after sync completes (service will return new values)
        this.load();
        alert('Sync process started — data will refresh shortly.');
      },
      error: (err) => {
        console.error('Sync failed', err);
        alert('Sync failed. See console for details.');
      },
    });
  }
}
