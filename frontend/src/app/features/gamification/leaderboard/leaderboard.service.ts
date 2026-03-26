import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { GamificationService } from '../../../core/api/gamification.service';

@Injectable({
  providedIn: 'root'
})
export class LeaderboardService {
  constructor(private gamification: GamificationService) {}

  getClassLeaderboard(classId: number): Observable<any[]> {
    return this.gamification.getClassLeaderboard(classId);
  }

  getMyClassLeaderboard(): Observable<any[]> {
    return this.gamification.getMyClassLeaderboard();
  }
}
