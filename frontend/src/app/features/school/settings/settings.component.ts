import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { SchoolsService } from '../../../core/api/schools.service';

@Component({
  selector: 'app-settings',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './settings.component.html',
  styleUrl: './settings.component.scss'
})
export class SettingsComponent implements OnInit {
  private schoolsService = inject(SchoolsService);

  schoolData: any = null;
  loading = true;
  saveSuccess = false;

  // Notification preferences — persisted to localStorage (no backend endpoint needed)
  notifSyncComplete = true;
  notifSecurity = false;

  ngOnInit(): void {
    // Load notification prefs from localStorage
    try {
      const raw = localStorage.getItem('oglh_notif');
      if (raw) {
        const n = JSON.parse(raw);
        this.notifSyncComplete = n.syncComplete ?? true;
        this.notifSecurity = n.security ?? false;
      }
    } catch { /* ignore parse errors */ }

    this.schoolsService.getProfile().subscribe({
      next: (data) => { this.schoolData = data; this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  toggleNotif(key: 'syncComplete' | 'security'): void {
    if (key === 'syncComplete') this.notifSyncComplete = !this.notifSyncComplete;
    if (key === 'security') this.notifSecurity = !this.notifSecurity;
    this.saveNotifications();
  }

  saveNotifications(): void {
    localStorage.setItem('oglh_notif', JSON.stringify({
      syncComplete: this.notifSyncComplete,
      security: this.notifSecurity
    }));
    this.saveSuccess = true;
    setTimeout(() => this.saveSuccess = false, 2000);
  }

  changePassword(): void {
    window.location.href = '/school/profile';
  }
}
