import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router, NavigationEnd } from '@angular/router';
import { filter, startWith } from 'rxjs/operators';
import { Subscription } from 'rxjs';
import { SchoolsService } from '../../core/api/schools.service';

@Component({
  selector: 'app-school',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './school.component.html',
  styleUrls: ['./school.component.scss']
})
export class SchoolComponent implements OnInit, OnDestroy {
  private router = inject(Router);
  private schoolsService = inject(SchoolsService);
  private subs = new Subscription();

  isCollapsed = false;
  currentPageTitle = 'Dashboard';
  schoolName = 'OGLH Admin';
  adminName = 'School Admin';
  adminInitial = 'SA';
  globalSearch = '';

  ngOnInit(): void {
    // 🧭 Sync title with route
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd),
      startWith(new NavigationEnd(0, this.router.url, this.router.url))
    ).subscribe(() => {
      this.updateTitle();
    });

    // 🏫 React to school name changes (profile edits update this live)
    this.subs.add(
      this.schoolsService.schoolName$.subscribe(name => {
        this.schoolName = name || 'OGLH Admin';
      })
    );

    // 🏫 Fetch full profile (sets adminName + seeds schoolName$ via tap)
    this.subs.add(
      this.schoolsService.getProfile().subscribe({
        next: (data) => {
          if (data) {
            this.adminName = data.adminName || 'School Admin';
            this.adminInitial = this.adminName.charAt(0).toUpperCase();
          }
        },
        error: () => { /* Non-fatal: layout still works */ }
      })
    );
  }

  ngOnDestroy(): void {
    this.subs.unsubscribe();
  }

  toggleSidebar() {
    this.isCollapsed = !this.isCollapsed;
  }

  onGlobalSearch(q: string): void {
    if (q.length > 1) {
      this.router.navigate(['/school/user-management'], { queryParams: { q } });
    }
  }

  private updateTitle() {
    const url = this.router.url;
    if (url.includes('user-management')) this.currentPageTitle = 'User Management';
    else if (url.includes('manage-classes')) this.currentPageTitle = 'Manage Classes';
    else if (url.includes('analytics-reports')) this.currentPageTitle = 'Analytics & Reports';
    else if (url.includes('profile')) this.currentPageTitle = 'My Profile';
    else if (url.includes('settings')) this.currentPageTitle = 'Settings';
    else this.currentPageTitle = 'Dashboard';
  }
}
