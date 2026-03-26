import { Component, computed, signal, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { UserService } from '../user.service';
import { User, Role } from '../user.model';
import { ClassesService, Class } from '../../../../core/api/classes.service';

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './user-list.component.html',
  styleUrls: ['./user-list.component.scss']
})
export class UserManagementComponent implements OnInit {
  private userService = inject(UserService);
  private classesService = inject(ClassesService);

  // Signals
  usersSignal = this.userService.usersSignal;
  classesSignal = signal<Class[]>([]);
  loadingSignal = this.userService.loading;
  errorSignal = this.userService.error;
  stats = computed(() => this.userService.getStats());

  search = signal('');
  roleFilter = signal<'All Roles' | Role>('All Roles');
  page = signal(1);
  pageSize = 10;
  
  showAddForm = false;

  startIndex = computed(() => {
    if (this.filteredUsers().length === 0) return 0;
    return (this.page() - 1) * this.pageSize + 1;
  });

  endIndex = computed(() => {
    return Math.min(this.page() * this.pageSize, this.filteredUsers().length);
  });

  newUser = {
    username: '',
    email: '',
    password: '',
    role: 'Student' as Role,
    classId: null as number | null
  };

  filteredUsers = computed(() => {
    let list = this.usersSignal();
    const q = this.search().toLowerCase();
    const r = this.roleFilter();

    if (q) {
      list = list.filter((u: User) => u.name.toLowerCase().includes(q));
    }
    if (r !== 'All Roles') {
      list = list.filter((u: User) => u.role === r);
    }
    return list;
  });

  totalPages = computed(() => Math.ceil(this.filteredUsers().length / this.pageSize));

  pagedUsers = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.filteredUsers().slice(start, start + this.pageSize);
  });

  pageNumbers = computed(() => {
    const total = this.totalPages();
    return Array.from({ length: total }, (_, i) => i + 1);
  });

  ngOnInit(): void {
    this.userService.loadUsers();
    this.classesService.getClasses().subscribe((cls: Class[]) => this.classesSignal.set(cls));
  }

  onSearchChange(event: Event) { this.page.set(1); }
  onRoleChange(event: Event) { this.page.set(1); }

  goToPage(n: number) {
    if (n < 1 || n > this.totalPages()) return;
    this.page.set(n);
  }

  nextPage() { this.goToPage(this.page() + 1); }
  prevPage() { this.goToPage(this.page() - 1); }

  addUser() {
    if (!this.newUser.username?.trim() || !this.newUser.password?.trim()) {
      alert('Username and password are required');
      return;
    }

    const payload = {
      username: this.newUser.username.trim(),
      email: this.newUser.email?.trim() || undefined,
      password: this.newUser.password.trim(),
      role: this.newUser.role,
      classId: this.newUser.classId
    };

    this.userService.addUser(payload, () => {
      this.showAddForm = false;
      this.newUser = { username: '', email: '', password: '', role: 'Student', classId: null };
    });
  }

  deleteUser(id: number) {
    if (!confirm('Delete this user?')) return;
    this.userService.deleteUser(id);
  }

  editUser(user: User) {
    const newRole: Role = user.role === 'Teacher' ? 'Student' : 'Teacher';
    this.userService.updateUser({ ...user, role: newRole });
  }
}
