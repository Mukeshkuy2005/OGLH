import { Injectable, signal, inject } from '@angular/core';
import { User } from './user.model';
import { SchoolsService, SchoolUser } from '../../../core/api/schools.service';

@Injectable({ providedIn: 'root' })
export class UserService {
  private schoolsService = inject(SchoolsService);

  usersSignal = signal<User[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);

  loadUsers(): void {
    this.loading.set(true);
    this.error.set(null);
    this.schoolsService.getUsers().subscribe({
      next: (list) => {
        const users: User[] = (list ?? []).map((u: SchoolUser) => ({
          id: u.id,
          name: u.name,
          role: this.mapRole(u.role),
          class: undefined
        }));
        this.usersSignal.set(users);
        this.loading.set(false);
      },
      error: (err: unknown) => {
        this.error.set((err as { error?: { message?: string } })?.error?.message || 'Failed to load users');
        this.usersSignal.set([]);
        this.loading.set(false);
      }
    });
  }

  private mapRole(role: string): 'Teacher' | 'Student' | 'Admin' {
    const r = (role || '').toLowerCase();
    if (r === 'teacher') return 'Teacher';
    if (r === 'student') return 'Student';
    if (r === 'admin' || r === 'school') return 'Admin';
    return 'Student';
  }

  getStats() {
    const users = this.usersSignal();
    return {
      total: users.length,
      teachers: users.filter(u => u.role === 'Teacher').length,
      students: users.filter(u => u.role === 'Student').length,
      admins: users.filter(u => u.role === 'Admin').length
    };
  }

  addUser(_user: User): void {
    alert('Adding users is not available yet. Contact platform admin.');
  }

  updateUser(_updated: User): void {
    alert('Editing users is not available yet. Contact platform admin.');
  }

  deleteUser(_id: number): void {
    alert('Deleting users is not available yet. Contact platform admin.');
  }
}
