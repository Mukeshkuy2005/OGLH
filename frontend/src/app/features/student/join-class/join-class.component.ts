import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ClassesService } from '../../../core/api/classes.service';
import { AuthService } from '../../../core/auth/auth.service';
import { getErrorMessage } from '../../../core/api/error.utils';

@Component({
  selector: 'app-join-class',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './join-class.component.html',
  styleUrls: ['./join-class.component.scss']
})
export class JoinClassComponent {
  code = '';
  loading = false;
  message = '';
  error = false;

  constructor(
    private classesService: ClassesService,
    private authService: AuthService
  ) {}

  joinClass() {
    if (!this.code.trim()) return;
    this.loading = true;
    this.message = '';
    this.error = false;

    this.classesService.joinClass(this.code.trim()).subscribe({
      next: (res: any) => {
        this.loading = false;
        if (res.message && !res.classId) {
          this.error = true;
          this.message = res.message;
        } else {
          this.message = res.message || 'Joined class successfully!';
          this.code = '';
        }
      },
      error: (err: any) => {
        this.loading = false;
        this.error = true;
        this.message = getErrorMessage(err, 'Failed to join class');
      }
    });
  }
}
