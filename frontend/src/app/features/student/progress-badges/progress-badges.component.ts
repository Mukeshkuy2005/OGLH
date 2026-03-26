import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';

interface Badge { id: number; name: string; icon: string; description: string; earned: boolean; date?: string; }
interface Achievement { id: number; title: string; date: string; icon: string; xp: number; }
interface Leader { rank: number; name: string; score: number; isMe: boolean; change: 'up' | 'down' | 'stable'; }

@Component({
  selector: 'app-progress-badges',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './progress-badges.component.html',
  styleUrl: './progress-badges.component.scss'
})
export class ProgressBadgesComponent implements OnInit {
  studentName = 'John Doe';
  currentLevel = 12;
  currentXP = 4520;
  nextLevelXP = 5000;
  totalPoints = 850;

  badges: Badge[] = [
    { id: 1, name: 'Sun Catcher', icon: '☀️', description: 'Complete 5 solar energy lessons.', earned: true, date: 'Oct 20, 2025' },
    { id: 2, name: 'Quick Thinker', icon: '⚡', description: 'Perfect score on a quiz in < 2 mins.', earned: true, date: 'Nov 02, 2025' },
    { id: 3, name: 'Lab Assistant', icon: '🧪', description: 'Help 3 other students in discussion.', earned: false },
    { id: 4, name: 'Data Wizard', icon: '📊', description: 'Analyze 10 datasets in assignments.', earned: false },
    { id: 5, name: 'Early Bird', icon: '🐦', description: 'Finish an assignment before midday.', earned: true, date: 'Nov 05, 2025' },
    { id: 6, name: 'Global Citizen', icon: '🌍', description: 'Learn about 3 different countries.', earned: false }
  ];

  achievements: Achievement[] = [
    { id: 1, title: 'Mastered Solar Conversions', date: '2 hours ago', icon: '💎', xp: 250 },
    { id: 2, title: '7 Day Streak Active', date: 'Yesterday', icon: '🔥', xp: 500 },
    { id: 3, title: 'Quiz Whiz: Science', date: 'Nov 12', icon: '🎓', xp: 150 }
  ];

  leaderboard: Leader[] = [
    { rank: 1, name: 'Sarah Miller', score: 5120, isMe: false, change: 'stable' },
    { rank: 2, name: 'Mike Chen', score: 4980, isMe: false, change: 'up' },
    { rank: 3, name: 'Emily Watts', score: 4650, isMe: false, change: 'down' },
    { rank: 4, name: 'John Doe', score: 4520, isMe: true, change: 'up' },
    { rank: 5, name: 'Priya Kumar', score: 4410, isMe: false, change: 'stable' }
  ];

  ngOnInit(): void {}

  getXPPercentage(): number {
    return (this.currentXP / this.nextLevelXP) * 100;
  }
}
