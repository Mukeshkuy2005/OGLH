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
  exportLoading = false;
  today = new Date();

  constructor(
    private reportsService: ReportsService,
    private dashboardService: DashboardService
  ) {}

  ngOnInit(): void {
    let statsLoaded = false;
    let studentsLoaded = false;
    let summariesLoaded = false;

    const checkComplete = () => {
      if (statsLoaded && studentsLoaded && summariesLoaded) {
        this.loading = false;
      }
    };

    this.dashboardService.getClassSummaries().subscribe({
      next: (summaries) => {
        if (summaries && summaries.length > 0) {
          this.classSummary = summaries as ClassSummary[];
        } else {
          this.classSummary = this.reportsService.getClassSummary() as ClassSummary[];
        }
        summariesLoaded = true;
        checkComplete();
      },
      error: () => {
        this.classSummary = this.reportsService.getClassSummary() as ClassSummary[];
        summariesLoaded = true;
        checkComplete();
      }
    });

    this.dashboardService.getStats().subscribe({
      next: (stats) => {
        if (stats) {
          this.quickStats = [
            { title: 'Total Students', value: stats.totalStudents || 0 },
            { title: 'Total Teachers', value: stats.totalTeachers || 0 },
            { title: 'Total Classes', value: stats.totalClasses || 0 },
            { title: 'Pending Syncs', value: stats.pendingSyncs || 0 }
          ];
        }
        statsLoaded = true;
        checkComplete();
      },
      error: () => {
        // Retain mock stats if real fetch fails
        this.quickStats = [
          { title: 'Total Students', value: 1240 },
          { title: 'Total Teachers', value: 48 },
          { title: 'Total Classes', value: 32 },
          { title: 'Pending Syncs', value: 5 }
        ];
        statsLoaded = true;
        checkComplete();
      }
    });

    this.dashboardService.getTopStudents().subscribe({
      next: (students) => {
        const ranks = ['🥇', '🥈', '🥉'];
        const colors = ['gold', 'silver', 'bronze'];
        this.topStudents = (students || []).slice(0, 5).map((s, i) => ({
          rank: i < ranks.length ? ranks[i] : `${i + 1}`,
          name: s?.name || 'Unknown',
          class: s?.className || 'N/A',
          score: s?.score != null ? `${s.score}%` : '0%',
          color: i < colors.length ? colors[i] : ''
        }));
        studentsLoaded = true;
        checkComplete();
      },
      error: () => { 
        // Provide mock top students if real fetch fails
        this.topStudents = [
          { rank: '🥇', name: 'Arjun Mehta', class: 'Class 10-A', score: '98%', color: 'gold' },
          { rank: '🥈', name: 'Sriya Reddy', class: 'Class 9-C', score: '95%', color: 'silver' },
          { rank: '🥉', name: 'Rahul Varma', class: 'Class 10-B', score: '92%', color: 'bronze' }
        ];
        studentsLoaded = true;
        checkComplete();
      }
    });
  }

  exportReport(): void {
    this.exportLoading = true;
    try {
      const lines: string[] = [];
      lines.push('OGLH School Analytics Report');
      lines.push(`Generated: ${new Date().toLocaleDateString()}`);
      lines.push('');
      lines.push('Quick Stats');
      lines.push('Metric,Value');
      this.quickStats.forEach(s => lines.push(`${s.title},${s.value}`));
      lines.push('');
      lines.push('Top Students');
      lines.push('Rank,Name,Class,Score');
      this.topStudents.forEach(s => lines.push(`${s.rank},${s.name},${s.class},${s.score}`));
      lines.push('');
      lines.push('Class Summary');
      lines.push('Class,Teacher,Students,Attendance,Grade,Status');
      this.classSummary.forEach(c => lines.push(`${c.name},${c.teacher},${c.students},${c.attendance},${c.grade},${c.status}`));

      const csv = lines.join('\n');
      const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `oglh_report_${new Date().toISOString().slice(0, 10)}.csv`;
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      URL.revokeObjectURL(url);
    } finally {
      this.exportLoading = false;
    }
  }
}
