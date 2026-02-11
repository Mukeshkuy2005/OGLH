import { Injectable } from '@angular/core';
import { ClassesService as SchoolClassesService } from '../../school/manage-classes/classes.service';

@Injectable({ providedIn: 'root' })
export class ClassesService {
  constructor(private schoolClasses: SchoolClassesService) {}

  getAll() {
    return this.schoolClasses.getAll();
  }

  addClass(data: any) {
    return this.schoolClasses.addClass(data);
  }

  deleteClass(id: string) {
    return this.schoolClasses.deleteClass(id);
  }

  getJoinCode(classId: number) {
    return this.schoolClasses.getJoinCode(classId);
  }
}
