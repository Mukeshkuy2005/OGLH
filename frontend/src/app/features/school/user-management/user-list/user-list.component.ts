import { Component, computed, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { UserService } from '../user.service';
import { User, Role } from '../user.model';

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './user-list.component.html',
  styleUrls: ['./user-list.component.scss']
})
export class UserManagementComponent implements OnInit {
  search = signal('');
  roleFilter = signal<'All Roles' | Role | string>('All Roles');
  page = signal(1);
  pageSize = 8;

  constructor(public userService: UserService) {}

  ngOnInit(): void {
    this.userService.loadUsers();
  }

  get users() {
    return this.userService.usersSignal;
  }

  newUser: Partial<User> & { classesString?: string } = {
    name: '',
    role: 'Student',
    class: '',
    classesString: ''
  };

  filteredUsers = computed(() => {
    const q = this.search().trim().toLowerCase();
    const role = this.roleFilter();
    const all = this.users();
    return all.filter((u: User) => {
      const matchesName = !q || u.name.toLowerCase().includes(q);
      const matchesRole = role === 'All Roles' || role === u.role;
      return matchesName && matchesRole;
    });
  });

  pagedUsers = computed(() => {
    const list = this.filteredUsers();
    const start = (this.page() - 1) * this.pageSize;
    return list.slice(start, start + this.pageSize);
  });

  totalPages = computed(() => Math.max(1, Math.ceil(this.filteredUsers().length / this.pageSize)));
  pageNumbers = computed(() => Array.from({ length: this.totalPages() }, (_, i) => i + 1));
  stats = computed(() => this.userService.getStats());
  get loadingSignal() { return this.userService.loading; }
  get errorSignal() { return this.userService.error; }

  onSearchChange(_: Event) {
    this.page.set(1);
  }

  onRoleChange(_: Event) {
    this.page.set(1);
  }

  goToPage(n: number) {
    if (n < 1 || n > this.totalPages()) return;
    this.page.set(n);
  }

  nextPage() { this.goToPage(this.page() + 1); }
  prevPage() { this.goToPage(this.page() - 1); }

  // 🆕 manual add
  addUser() {
  if (!this.newUser.name?.trim()) {
    alert('Please enter a name');
    return;
  }

  const role = this.newUser.role as Role;

  const user: User = {
    id: Date.now(),
    name: this.newUser.name.trim(),
    role,
    class: role === 'Student' ? this.newUser.class : (this.newUser.classesString?.split(',').map(c => c.trim()).filter(c => c)[0] ?? undefined)
  };

  this.userService.addUser(user);

  // reset form
  this.newUser = { name: '', role: 'Student', class: '' };
  this.page.set(1);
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
