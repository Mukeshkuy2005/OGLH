import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { DashboardService } from './dashboard.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  studentName = 'NAMIT';
  lessons: any[] = [];
  progress = 75;
  badges = ['⚡', '✔', '🎖', '+'];
  leaderboard = [
    { name: 'Anjali Sharma', points: 1250 },
    { name: 'Rohan (You)', points: 1100, highlight: true },
    { name: 'Vikram Singh', points: 980 }
  ];
  downloads = 3;

  constructor(private dashboardService: DashboardService) {}

  ngOnInit(): void {
    // Fetch dashboard data dynamically (simulation for now)
    this.dashboardService.getLessons().subscribe(data => this.lessons = data);
  }

  logout() {
    alert('You have logged out successfully!');
  }
}
