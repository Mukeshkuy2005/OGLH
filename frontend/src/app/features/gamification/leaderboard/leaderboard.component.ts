import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LeaderboardService } from './leaderboard.service';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-leaderboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './leaderboard.component.html',
  styleUrl: './leaderboard.component.scss'
})
export class LeaderboardComponent implements OnInit {
  leaderboard: any[] = [];
  loading = true;
  classId!: number;

  constructor(
    private leaderboardService: LeaderboardService,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    const routeClassId = this.route.snapshot.paramMap.get('classId');
    this.classId = routeClassId ? Number(routeClassId) : 0;
    this.loadLeaderboard();
  }

  loadLeaderboard(): void {
    this.loading = true;
    const request$ = this.classId > 0 
      ? this.leaderboardService.getClassLeaderboard(this.classId)
      : this.leaderboardService.getMyClassLeaderboard();

    request$.subscribe({
      next: (data) => {
        this.leaderboard = data || [];
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      }
    });
  }

  getMedal(rank: number): string {
    if (rank === 1) return '🥇';
    if (rank === 2) return '🥈';
    if (rank === 3) return '🥉';
    return '';
  }
}
