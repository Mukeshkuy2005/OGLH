import { Component, AfterViewInit, ElementRef, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import Chart from 'chart.js/auto';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-performance-chart',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './performance-chart.component.html',
  styleUrls: ['./performance-chart.component.scss']
})
export class PerformanceChartComponent implements AfterViewInit {
  @ViewChild('attendanceChart') attendanceChart!: ElementRef<HTMLCanvasElement>;

  ngAfterViewInit(): void {
    const ctx = this.attendanceChart.nativeElement.getContext('2d');
    if (!ctx) return;

    new Chart(ctx, {
      type: 'bar',
      data: {
        labels: ['May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct'],
        datasets: [{
          label: 'Attendance %',
          data: [90, 93, 88, 91, 92, 94],
          backgroundColor: '#5a4ff2',
          borderRadius: 6
        }]
      },
      options: {
        responsive: true,
        plugins: {
          legend: { display: false }
        },
        scales: {
          y: { beginAtZero: true, ticks: { color: '#555' } },
          x: { ticks: { color: '#555' } }
        }
      }
    });
  }
}
