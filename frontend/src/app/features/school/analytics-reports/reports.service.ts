import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ReportsService {

  constructor() {}

  // ✅ Quick Stats — matches QuickStat interface
  getQuickStats() {
    return [
      { title: 'Total Students', value: 480 },
      { title: 'Average Attendance', value: '91%' },
      { title: 'Active Classes', value: 12 },
      { title: 'Top Grade', value: 'A+' }
    ];
  }

  // ✅ Class Summary — matches ClassSummary interface exactly
  getClassSummary() {
    return [
      {
        name: '5A',
        teacher: 'Mrs. Sharma',
        students: 32,
        attendance: '95%',
        grade: 'A',
        status: 'good'   // 👈 must be one of "good" | "average" | "poor"
      },
      {
        name: '6B',
        teacher: 'Mr. Raj',
        students: 28,
        attendance: '85%',
        grade: 'B',
        status: 'average'
      },
      {
        name: '7C',
        teacher: 'Ms. Meena',
        students: 25,
        attendance: '72%',
        grade: 'C',
        status: 'poor'
      }
    ]; // ✅ No `as const`, so no readonly typing issue
  }

  // ✅ Top Students — matches TopStudent interface
  getTopStudents() {
    return [
      { rank: '🥇', name: 'Aarav Gupta', class: '7C', score: '98%', color: 'gold' },
      { rank: '🥈', name: 'Isha Mehta', class: '6B', score: '95%', color: 'silver' },
      { rank: '🥉', name: 'Rohit Das', class: '5A', score: '93%', color: 'bronze' }
    ];
  }
}
