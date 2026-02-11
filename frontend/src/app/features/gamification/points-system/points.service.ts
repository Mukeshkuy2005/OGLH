import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { GamificationService } from '../../../core/api/gamification.service';

@Injectable({
  providedIn: 'root'
})
export class PointsService {
  constructor(private gamification: GamificationService) {}

  // Backend currently exposes badges/leaderboard; provide points-related helpers as needed.
  getUserBadges(userId: number): Observable<any[]> {
    return this.gamification.getUserBadges(userId);
  }

  // Placeholder for future points endpoint — return empty observable for now
  getUserPoints(userId: number): Observable<any> {
    return of({ points: 0 });
  }
}
