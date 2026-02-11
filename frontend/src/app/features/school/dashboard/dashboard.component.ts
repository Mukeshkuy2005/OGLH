// src/app/features/school/dashboard/dashboard.component.ts
import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { Observable } from 'rxjs';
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

  // Observables exposed to template
  stats$!: Observable<DashboardStats>;
  topStudents$!: Observable<Student[]>;
  pendingSyncs$!: Observable<SyncLog[]>;

  // search input
  query = '';

  ngOnInit(): void {
    this.load();
  }

  load() {
    this.stats$ = this.dashboardService.getStats();
    this.topStudents$ = this.dashboardService.getTopStudents();
    this.pendingSyncs$ = this.dashboardService.getPendingSyncs();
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
