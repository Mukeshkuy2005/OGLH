import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { ProgressService } from '../../../core/api/progress.service';

@Component({
  selector: 'app-class-progress',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './class-progress.component.html',
  styleUrl: './class-progress.component.scss'
})
export class ClassProgressComponent implements OnInit {
  classId: number | null = null;
  progress: any = null;
  loading = true;

  constructor(
    private route: ActivatedRoute,
    private progressService: ProgressService
  ) {}

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('classId');
    this.classId = id ? +id : null;
    if (this.classId) this.loadProgress();
    else this.loading = false;
  }

  loadProgress() {
    if (!this.classId) return;
    this.loading = true;
    this.progressService.getClassProgress(this.classId).subscribe({
      next: data => {
        this.progress = data;
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }
}
