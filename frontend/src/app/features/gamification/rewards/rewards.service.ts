import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { GamificationService } from '../../../core/api/gamification.service';

@Injectable({
  providedIn: 'root'
})
export class RewardsService {
  constructor(private gamification: GamificationService) {}

  // For now map badges to rewards
  getRewardsForUser(userId: number): Observable<any[]> {
    return this.gamification.getUserBadges(userId);
  }
}
