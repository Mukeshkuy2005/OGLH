import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PerformanceChartComponent } from '../performance-chart/performance-chart.component';
import { ReportsService } from '../reports.service';
import { RouterModule } from '@angular/router';
import { DashboardService } from '../../dashboard/dashboard.service';

interface QuickStat { title: string; value: string | number; }
interface ClassSummary { name: string; teacher: string; students: number; attendance: string; grade: string; status: 'good' | 'average' | 'poor'; }
interface TopStudent { rank: string; name: string; class: string; score: string; color: string; }

@Component({
  selector: 'app-reports-dashboard',
  standalone: true,
  imports: [CommonModule, PerformanceChartComponent, RouterModule],
  templateUrl: './reports-dashboard.component.html',
  styleUrls: ['./reports-dashboard.component.scss']
})
export class ReportsDashboardComponent implements OnInit {
  quickStats: QuickStat[] = [];
  classSummary: ClassSummary[] = [];
  topStudents: TopStudent[] = [];
  loading = true;

  constructor(
    private reportsService: ReportsService,
    private dashboardService: DashboardService
  ) {}

  ngOnInit(): void {
    this.classSummary = this.reportsService.getClassSummary() as ClassSummary[];
    this.dashboardService.getStats().subscribe({
      next: (stats) => {
        this.quickStats = [
          { title: 'Total Students', value: stats.totalStudents },
          { title: 'Total Teachers', value: stats.totalTeachers },
          { title: 'Total Classes', value: stats.totalClasses },
          { title: 'Pending Syncs', value: stats.pendingSyncs }
        ];
        this.loading = false;
      },
      error: () => { this.quickStats = []; this.loading = false; }
    });
    this.dashboardService.getTopStudents().subscribe({
      next: (students) => {
        const ranks = ['🥇', '🥈', '🥉'];
        const colors = ['gold', 'silver', 'bronze'];
        this.topStudents = (students ?? []).slice(0, 5).map((s, i) => ({
          rank: ranks[i] || `${i + 1}`,
          name: s.name,
          class: s.className,
          score: `${s.score}%`,
          color: colors[i] || ''
        }));
      },
      error: () => { this.topStudents = []; }
    });
  }

  exportReport(): void {
    alert('Report export coming soon.');
  }
}
