import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { DashboardService } from './dashboard.service';

@Component({
  selector: 'app-teacher-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  stats = { totalClasses: 0, totalAssignments: 0 };
  recentClasses: any[] = [];
  recentAssignments: any[] = [];
  loading = true;

  constructor(private dashboardService: DashboardService) {}

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading = true;
    this.dashboardService.getStats().subscribe({
      next: s => {
        this.stats = s;
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
    this.dashboardService.getRecentClasses().subscribe(c => this.recentClasses = c);
    this.dashboardService.getRecentAssignments().subscribe(a => this.recentAssignments = a);
  }
}
