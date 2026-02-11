import { Component, signal } from '@angular/core';
import { Course } from '../../../core/api/models/course.model';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-courses',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './courses.component.html',
  styleUrls: ['./courses.component.scss']
})
export class CoursesComponent {
    selectedGrade = signal<string>('all');

  // Button configuration
  gradeButtons = [
    { label: 'All Grades', value: 'all' },
    { label: 'Grade 6–8', value: '6-8' },
    { label: 'Grade 9–10', value: '9-10' },
    { label: 'Grade 11–12', value: '11-12' },
  ];

  // Course data
  courses: Course[] = [
    { image: 'assets/science6.jpg', title: 'Science Quest (Grades 6–8)', description: 'Explore basic physics, chemistry, and biology through mini-games and experiments.', tag: 'Gamified Modules', grade: '6-8' },
    { image: 'assets/math6.jpg', title: 'Math Adventure', description: 'Conquer mathematical challenges with puzzles, leaderboards, and real-time scoring.', tag: 'Interactive Challenges', grade: '6-8' },
    { image: 'assets/physics.jpg', title: 'Physics Lab Simulator', description: 'Learn motion, energy, and electricity using offline experiments and visual simulations.', tag: 'Virtual Experiments', grade: '9-10' },
    { image: 'assets/chemistry.jpg', title: 'Chemistry Explorer', description: 'Mix compounds, learn reactions, and unlock chemistry mysteries with a game-like experience.', tag: 'Offline Labs', grade: '9-10' },
    { image: 'assets/computer.jpg', title: 'Computer Science Essentials', description: 'Build logic and algorithms through interactive coding puzzles — all offline!', tag: 'STEM Coding', grade: '11-12' },
    { image: 'assets/math12.jpg', title: 'Advanced Mathematics', description: 'Crack complex problems using visual aids, practice levels, and gamified quizzes.', tag: 'Adaptive Learning', grade: '11-12' },
  ];

  // Computed signal for filtered list
  filteredCourses = () =>
    this.selectedGrade() === 'all'
      ? this.courses
      : this.courses.filter(c => c.grade === this.selectedGrade());

  filterCourses(grade: string) {
    this.selectedGrade.set(grade);
  }
}
