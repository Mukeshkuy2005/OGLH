import { Injectable } from '@angular/core';
import { Observable, forkJoin, map } from 'rxjs';
import { ProgressService as CoreProgressService } from '../../../core/api/progress.service';
import { GamificationService } from '../../../core/api/gamification.service';

@Injectable({
  providedIn: 'root'
})
export class ProgressService {
  constructor(
    private coreProgress: CoreProgressService,
    private gamification: GamificationService
  ) {}

  // Return both progress summary and badges together
  getUserProgressWithBadges(userId: number): Observable<{ progress: any; badges: any[] }> {
    return forkJoin({
      progress: this.coreProgress.getUserProgress(userId),
      badges: this.gamification.getUserBadges(userId)
    });
  }

  getUserProgress(userId: number) {
    return this.coreProgress.getUserProgress(userId);
  }
}
