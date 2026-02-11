import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ClassesService } from '../classes.service';
import { RouterModule, Router } from '@angular/router';
import { getErrorMessage } from '../../../../core/api/error.utils';

@Component({
  selector: 'app-classes-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './classes-list.component.html',
  styleUrls: ['./classes-list.component.scss']
})
export class ClassesListComponent implements OnInit {
  classes: Array<{ classId: number; name: string; teacher: string; students: number; created: string }> = [];

  constructor(private classesService: ClassesService, private router: Router) {}

  ngOnInit(): void {
    this.loadClasses();
  }

  loadClasses() {
    this.classesService.getAll().subscribe({
      next: data => {
        this.classes = (data ?? []).map((c: any) => ({
          classId: c.classId ?? c.id,
          name: c.name ?? '',
          teacher: c.teacher ?? '—',
          students: c.students ?? 0,
          created: c.created ?? '—'
        }));
      },
      error: () => { this.classes = []; }
    });
  }

  refreshList() {
    this.loadClasses();
  }

  addClass() {
    // navigate to the route which shows the form
    this.router.navigate(['/school/manage-classes/form']);
  }

  editClass(classItem: any) {
    // navigate to form; optionally add state or query param for editing
    this.router.navigate(['/school/manage-classes/form'], { state: { classItem } });
  }

  deleteClass(classItem: any) {
    const id = classItem.classId ?? classItem.id;
    if (!id || !confirm(`Are you sure you want to delete class ${classItem.name}?`)) return;
    this.classesService.deleteClass(String(id)).subscribe({
      next: () => this.loadClasses(),
      error: err => alert(getErrorMessage(err, 'Failed to delete class'))
    });
  }
}
