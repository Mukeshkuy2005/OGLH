import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SchoolsService, UpdateProfileDto } from '../../../core/api/schools.service';

type ProfileTab = 'overview' | 'contact' | 'operational';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="enterprise-profile-container animate-in">
      
      <!-- ── 🏰 Premium Header ── -->
      <header class="profile-banner">
        <div class="cover-gradient"></div>
        <div class="header-content">
          <div class="profile-brand">
            <div class="logo-wrapper">
              <div class="logo-placeholder">{{ schoolData?.schoolName?.charAt(0) || 'S' }}</div>
              <button class="edit-logo-btn" title="Change Logo">
                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M23 19a2 2 0 0 1-2 2H3a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h4l2-3h6l2 3h4a2 2 0 0 1 2 2z"/><circle cx="12" cy="13" r="4"/></svg>
              </button>
            </div>
            <div class="title-meta">
              <h1 class="school-main-name">{{ schoolData?.schoolName || 'New Enterprise Institution' }}</h1>
              <div class="meta-badges">
                <span class="badge premium">Enterprise</span>
                <span class="badge location" *ngIf="schoolData?.location">
                  <svg xmlns="http://www.w3.org/2000/svg" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><path d="M20 10c0 6-8 12-8 12s-8-6-8-12a8 8 0 0 1 16 0Z"/><circle cx="12" cy="10" r="3"/></svg>
                  {{ schoolData?.location }}
                </span>
              </div>
            </div>
          </div>
          <div class="header-actions">
            <button class="btn-primary glow" (click)="saveFullProfile()" [disabled]="saving || !hasChanges()">
              <span *ngIf="!saving">Save Changes</span>
              <span *ngIf="saving" class="loader"></span>
            </button>
          </div>
        </div>
      </header>

      <!-- ── 📑 Navigation Tabs ── -->
      <nav class="profile-tabs">
        <button [class.active]="activeTab === 'overview'" (click)="activeTab = 'overview'">General Overview</button>
        <button [class.active]="activeTab === 'contact'" (click)="activeTab = 'contact'">Contact & Social</button>
        <button [class.active]="activeTab === 'operational'" (click)="activeTab = 'operational'">Operational Info</button>
      </nav>

      <div class="profile-content-grid">
        
        <!-- ── 📍 Tab: Overview ── -->
        <div class="tab-pane" *ngIf="activeTab === 'overview'">
          <div class="card editor-card">
            <div class="card-header">
              <h3><svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M3 9l9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z"/><polyline points="9 22 9 12 15 12 15 22"/></svg> Core Identity</h3>
              <p>Basic information used across the platform for registration and reports.</p>
            </div>
            <div class="form-grid">
              <div class="form-group">
                <label>Registered Administrator</label>
                <div class="readonly-field">
                  <span class="user-id-name">{{ schoolData?.adminName || 'Mukesh Kumar' }}</span>
                  <span class="tag">System User</span>
                </div>
              </div>
              <div class="form-group">
                <label>Institution Official Name</label>
                <input type="text" [(ngModel)]="editData.schoolName" placeholder="Enter formal school name">
              </div>
              <div class="form-group full">
                <label>About / Description</label>
                <textarea rows="4" [(ngModel)]="editData.description" placeholder="Describe the institution's mission, values, and history..."></textarea>
              </div>
              <div class="form-group">
                <label>System Identity Code</label>
                <div class="readonly-field">
                  <span class="code">SCH-{{ schoolData?.schoolId | number:'4.0-0' }}</span>
                  <span class="tag">Auto-Generated</span>
                </div>
              </div>
              <div class="form-group">
                <label>Primary Campus Location</label>
                <input type="text" [(ngModel)]="editData.location" placeholder="e.g. London, United Kingdom">
              </div>
            </div>
          </div>
        </div>

        <!-- ── 📞 Tab: Contact ── -->
        <div class="tab-pane" *ngIf="activeTab === 'contact'">
          <div class="card editor-card">
            <div class="card-header">
              <h3><svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72 12.84 12.84 0 0 0 .7 2.81 2 2 0 0 1-.45 2.11L8.09 9.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45 12.84 12.84 0 0 0 2.81.7A2 2 0 0 1 22 16.92z"/></svg> Contact Information</h3>
              <p>Public-facing contact details for stakeholders.</p>
            </div>
            <div class="form-grid">
              <div class="form-group">
                <label>Contact Person / Admin</label>
                <input type="text" [(ngModel)]="editData.contactPerson" placeholder="Full name of primary admin">
              </div>
               <div class="form-group">
                <label>Official Phone Number</label>
                <input type="tel" [(ngModel)]="editData.phone" placeholder="+1 (555) 000-0000">
              </div>
              <div class="form-group">
                <label>Official Email Address</label>
                <input type="email" [(ngModel)]="editData.officialEmail" placeholder="admin@institution.edu">
              </div>
              <div class="form-group">
                <label>Institution Website</label>
                <input type="url" [(ngModel)]="editData.website" placeholder="https://www.institution.edu">
              </div>
            </div>
          </div>
        </div>

        <!-- ── ⚙️ Tab: Operational ── -->
        <div class="tab-pane" *ngIf="activeTab === 'operational'">
          <div class="card editor-card">
            <div class="card-header">
              <h3><svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/></svg> Operational Timeline</h3>
              <p>Historical and administrative dates for the institution.</p>
            </div>
            <div class="form-grid">
              <div class="form-group">
                <label>Established Date</label>
                <input type="date" [ngModel]="editData.establishedDate | date:'yyyy-MM-dd'" (ngModelChange)="editData.establishedDate = $event">
              </div>
              <div class="form-group">
                <label>Platform Registration Date</label>
                <div class="readonly-field">
                  <span>{{ schoolData?.registeredAt | date:'longDate' }}</span>
                </div>
              </div>
            </div>
          </div>

          <!-- Subscription Status (Enterprise Info) -->
          <div class="card info-card dark">
             <div class="card-header white">
               <h3>Subscription Tier</h3>
               <span class="tier-chip">ACTIVE</span>
             </div>
             <div class="subscription-content">
                <div class="plan-info">
                   <h4>Enterprise Edition</h4>
                   <p>Unlimited users, advanced analytics, and AI-powered assets.</p>
                </div>
                <div class="plan-price">
                   <div class="price">Premium</div>
                   <div class="period">Billed Annually</div>
                </div>
             </div>
          </div>
        </div>

        <!-- ── 📢 Context sidebar ── -->
        <aside class="profile-sidebar">
          <div class="card status-card">
            <div class="completion-meta">
              <h4>Profile Completion</h4>
              <div class="progress-bar">
                <div class="progress" [style.width.%]="completionScore"></div>
              </div>
              <p>{{ completionScore }}% complete</p>
            </div>
            <ul class="completion-checklist">
              <li [class.done]="!!editData.description"><svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><polyline points="20 6 9 17 4 12"/></svg> Description</li>
              <li [class.done]="!!editData.phone"><svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><polyline points="20 6 9 17 4 12"/></svg> Phone Number</li>
              <li [class.done]="!!editData.website"><svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><polyline points="20 6 9 17 4 12"/></svg> Website URL</li>
              <li [class.done]="!!editData.contactPerson"><svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><polyline points="20 6 9 17 4 12"/></svg> Primary Contact</li>
            </ul>
          </div>

          <div class="card tip-card">
             <div class="icon">💡</div>
             <div class="txt">
               <strong>Enterprise Tip</strong>
               <p>A complete profile builds trust with stakeholders and creates more professional institutional reports.</p>
             </div>
          </div>
        </aside>

      </div>
      
      <!-- Feedback toasts -->
      <div class="toast success" *ngIf="showSuccess">
        <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><polyline points="20 6 9 17 4 12"/></svg>
        Successfully updated institution profile
      </div>
       <div class="toast error" *ngIf="showError">
        <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><line x1="12" x2="12" y1="8" y2="12"/><line x1="12" x2="12.01" y1="16" y2="16"/></svg>
        {{ errorMessage }}
      </div>

    </div>
  `,
  styles: `
    :host {
      --primary: #6366f1;
      --primary-glow: rgba(99, 102, 241, 0.4);
      --bg-surface: #ffffff;
      --bg-body: #f8fafc;
      --text-main: #1e293b;
      --text-muted: #64748b;
      --border: #e2e8f0;
      --glass: rgba(255, 255, 255, 0.7);
    }

    .enterprise-profile-container {
      display: flex;
      flex-direction: column;
      gap: 1.5rem;
      max-width: 1280px;
      margin: 0 auto;
      padding-bottom: 5rem;
    }

    /* ── Header Area ────────────────────────────────── */
    .profile-banner {
      position: relative;
      background: var(--bg-surface);
      border-radius: 24px;
      overflow: hidden;
      border: 1px solid var(--border);
      box-shadow: 0 4px 20px -2px rgba(0,0,0,0.05);

      .cover-gradient {
        height: 160px;
        background: linear-gradient(135deg, #4f46e5 0%, #7c3aed 50%, #db2777 100%);
        opacity: 0.9;
      }

      .header-content {
        padding: 0 2.5rem 1.75rem;
        display: flex;
        justify-content: space-between;
        align-items: flex-end;
        margin-top: -48px;
      }

      .profile-brand {
        display: flex;
        gap: 2rem;
        align-items: flex-end;
      }

      .logo-wrapper {
        position: relative;
        .logo-placeholder {
          width: 120px;
          height: 120px;
          background: #f1f5f9;
          border: 4px solid var(--bg-surface);
          border-radius: 32px;
          display: flex;
          align-items: center;
          justify-content: center;
          font-size: 3rem;
          font-weight: 800;
          color: var(--primary);
          box-shadow: 0 10px 25px -5px rgba(0,0,0,0.1);
        }
        .edit-logo-btn {
          position: absolute;
          bottom: 0;
          right: 0;
          background: var(--bg-surface);
          border: 1px solid var(--border);
          border-radius: 12px;
          width: 32px;
          height: 32px;
          display: flex;
          align-items: center;
          justify-content: center;
          cursor: pointer;
          color: var(--text-muted);
          transition: 0.2s;
          &:hover { color: var(--primary); border-color: var(--primary); transform: scale(1.1); }
        }
      }

      .title-meta {
        padding-bottom: 0.5rem;
        h1 { margin: 0; font-size: 1.75rem; font-weight: 800; color: var(--text-main); letter-spacing: -0.02em; }
        .meta-badges {
          display: flex;
          gap: 0.75rem;
          margin-top: 0.5rem;
          .badge {
            padding: 0.25rem 0.75rem;
            border-radius: 50px;
            font-size: 0.75rem;
            font-weight: 700;
            display: flex;
            align-items: center;
            gap: 0.35rem;
            &.premium { background: #e0e7ff; color: #4338ca; }
            &.location { background: #f1f5f9; color: #475569; }
          }
        }
      }
    }

    /* ── Tabs Navigation ────────────────────────────── */
    .profile-tabs {
      display: flex;
      gap: 1rem;
      border-bottom: 1px solid var(--border);
      padding: 0 1rem;
      
      button {
        background: none;
        border: none;
        padding: 1rem 1.5rem;
        font-size: 0.9rem;
        font-weight: 600;
        color: var(--text-muted);
        cursor: pointer;
        position: relative;
        transition: 0.2s;
        
        &:after {
          content: '';
          position: absolute;
          bottom: -1px;
          left: 0;
          width: 100%;
          height: 2px;
          background: var(--primary);
          transform: scaleX(0);
          transition: 0.2s;
        }
        
        &.active {
          color: var(--primary);
          &:after { transform: scaleX(1); }
        }
        
        &:hover:not(.active) { color: var(--text-main); }
      }
    }

    /* ── Content Grid ───────────────────────────────── */
    .profile-content-grid {
      display: grid;
      grid-template-columns: 1fr 340px;
      gap: 1.5rem;
    }
    @media (max-width: 1024px) {
      .profile-content-grid { grid-template-columns: 1fr; }
    }

    .card {
      background: var(--bg-surface);
      border-radius: 20px;
      border: 1px solid var(--border);
      padding: 1.75rem;
      box-shadow: 0 1px 3px rgba(0,0,0,0.02);
    }

    .card-header {
      margin-bottom: 2rem;
      h3 { margin: 0; display: flex; align-items: center; gap: 0.75rem; font-size: 1.15rem; font-weight: 700; color: var(--text-main); }
      p { margin: 0.5rem 0 0; font-size: 0.875rem; color: var(--text-muted); line-height: 1.5; }
      &.white h3 { color: white; }
    }

    /* ── Form Styling ───────────────────────────────── */
    .form-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 1.5rem;
    }
    .form-group.full { grid-column: span 2; }

    .form-group {
      display: flex;
      flex-direction: column;
      gap: 0.5rem;

      label { font-size: 0.8rem; font-weight: 700; color: var(--text-muted); text-transform: uppercase; letter-spacing: 0.02em; }
      
      input, textarea {
        background: #f8fafc;
        border: 1px solid var(--border);
        border-radius: 12px;
        padding: 0.75rem 1rem;
        font-size: 0.95rem;
        color: var(--text-main);
        outline: none;
        transition: 0.2s;
        &:focus { border-color: var(--primary); background: white; box-shadow: 0 0 0 4px var(--primary-glow); }
      }
      
      .readonly-field {
        background: #f1f5f9;
        border-radius: 12px;
        padding: 0.75rem 1rem;
        display: flex;
        justify-content: space-between;
        align-items: center;
        font-size: 0.95rem;
        font-weight: 600;
        color: var(--text-main);
        .code { font-family: monospace; letter-spacing: 0.05em; color: var(--primary); }
        .tag { font-size: 0.7rem; background: #cbd5e1; padding: 0.15rem 0.5rem; border-radius: 4px; color: #475569; }
      }
    }

    /* ── Sidebar ───────────────────────────────────── */
    .profile-sidebar {
      display: flex;
      flex-direction: column;
      gap: 1.5rem;
    }

    .status-card {
      .completion-meta {
        margin-bottom: 1.5rem;
        h4 { margin: 0; font-size: 0.95rem; font-weight: 700; color: var(--text-main); }
        p { margin: 0.5rem 0 0; font-size: 0.85rem; color: var(--text-muted); font-weight: 600; }
        .progress-bar {
          height: 8px; background: #f1f5f9; border-radius: 10px; margin-top: 1rem; overflow: hidden;
          .progress { height: 100%; baseline: 0; background: linear-gradient(90deg, #6366f1, #a855f7); transition: 1s cubic-bezier(0.16, 1, 0.3, 1); }
        }
      }
      
      .completion-checklist {
        list-style: none; padding: 0; margin: 0;
        li {
          display: flex; align-items: center; gap: 0.75rem; padding: 0.65rem 0;
          font-size: 0.85rem; font-weight: 600; color: #94a3b8;
          svg { opacity: 0.3; transition: 0.3s; }
          &.done { color: var(--text-main); svg { opacity: 1; color: #10b981; } }
        }
      }
    }

    .info-card.dark {
      background: #1e293b;
      color: white;
      .tier-chip { background: #334155; color: #cbd5e1; font-size: 0.7rem; padding: 0.25rem 0.6rem; border-radius: 6px; font-weight: 800; }
      .subscription-content {
        margin-top: 0.5rem;
        display: flex;
        justify-content: space-between;
        align-items: center;
        .plan-info { h4 { margin: 0; font-size: 1.1rem; } p { margin: 0.25rem 0 0; font-size: 0.8rem; color: #94a3b8; line-height: 1.4; } }
        .plan-price { text-align: right; .price { font-size: 1.25rem; font-weight: 800; color: #fbbf24; } .period { font-size: 0.7rem; color: #64748b; } }
      }
    }

    .tip-card {
      background: #fffbeb; border: 1px solid #fef3c7; display: flex; gap: 1rem; align-items: flex-start;
      .icon { font-size: 1.25rem; }
      .txt { strong { display: block; font-size: 0.85rem; color: #92400e; } p { margin: 0.25rem 0 0; font-size: 0.8rem; color: #b45309; line-height: 1.5; } }
    }

    /* ── Buttons & UI ───────────────────────────────── */
    .btn-primary {
      background: var(--primary);
      color: white;
      border: none;
      padding: 0.75rem 2rem;
      border-radius: 14px;
      font-size: 0.95rem;
      font-weight: 700;
      cursor: pointer;
      transition: 0.2s;
      display: flex; align-items: center; justify-content: center; min-width: 140px;
      &:hover:not(:disabled) { background: #4f46e5; transform: translateY(-2px); box-shadow: 0 8px 20px -5px var(--primary-glow); }
      &:disabled { opacity: 0.5; cursor: not-allowed; }
    }

    .loader {
      width: 20px; height: 20px; border: 3px solid rgba(255,255,255,0.3); border-top-color: #fff; border-radius: 50%;
      animation: rotate 0.8s linear infinite;
    }
    @keyframes rotate { to { transform: rotate(360deg); } }

    /* ── Toasts ─────────────────────────────────────── */
    .toast {
      position: fixed; bottom: 2rem; right: 2rem; padding: 1rem 1.5rem; border-radius: 12px;
      display: flex; align-items: center; gap: 0.75rem; font-weight: 700; font-size: 0.9rem;
      box-shadow: 0 10px 25px -5px rgba(0,0,0,0.1); animation: slideIn 0.3s cubic-bezier(0.16, 1, 0.3, 1);
      &.success { background: #064e3b; color: #6ee7b7; }
      &.error { background: #7f1d1d; color: #fca5a5; }
    }
    @keyframes slideIn { from { transform: translateY(2rem); opacity: 0; } }

    .animate-in { animation: fadeIn 0.5s ease-out; }
    @keyframes fadeIn { from { opacity: 0; transform: translateY(10px); } }
  `
})
export class ProfileComponent implements OnInit {
  private schoolsService = inject(SchoolsService);

  activeTab: ProfileTab = 'overview';
  schoolData: any = null;
  loading = true;
  
  // Enterprise Edit Model
  editData: UpdateProfileDto = {
    schoolName: '',
    location: '',
    description: '',
    contactPerson: '',
    website: '',
    phone: '',
    officialEmail: '',
    establishedDate: undefined
  };

  // UI State
  saving = false;
  showSuccess = false;
  showError = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile(): void {
    this.loading = true;
    this.schoolsService.getProfile().subscribe({
      next: (data) => {
        this.schoolData = data;
        // Sync edit model
        this.editData = {
          schoolName: data.schoolName || '',
          location: data.location || '',
          description: data.description || '',
          contactPerson: data.contactPerson || '',
          website: data.website || '',
          phone: data.phone || '',
          officialEmail: data.officialEmail || '',
          establishedDate: data.establishedDate ? new Date(data.establishedDate) : undefined
        };
        this.loading = false;
      },
      error: (err) => {
        console.error('Failed to load school profile', err);
        this.loading = false;
      }
    });
  }

  saveFullProfile(): void {
    if (!this.editData.schoolName.trim()) {
      this.triggerError('Institution name is required.');
      return;
    }

    this.saving = true;
    this.showError = false;
    
    // Process establishedDate if it's a string from the input
    const payload = { ...this.editData };
    if (typeof payload.establishedDate === 'string') {
      payload.establishedDate = new Date(payload.establishedDate);
    }

    this.schoolsService.updateProfile(payload).subscribe({
      next: (updated) => {
        this.schoolData = { ...this.schoolData, ...updated };
        this.saving = false;
        this.showSuccess = true;
        setTimeout(() => this.showSuccess = false, 3000);
      },
      error: (err) => {
        this.saving = false;
        this.triggerError(err?.error?.message || 'Failed to update enterprise profile.');
      }
    });
  }

  hasChanges(): boolean {
    if (!this.schoolData) return false;
    return this.editData.schoolName !== this.schoolData.schoolName ||
           this.editData.location !== this.schoolData.location ||
           this.editData.description !== (this.schoolData.description || '') ||
           this.editData.contactPerson !== (this.schoolData.contactPerson || '') ||
           this.editData.website !== (this.schoolData.website || '') ||
           this.editData.phone !== (this.schoolData.phone || '') ||
           this.editData.officialEmail !== (this.schoolData.officialEmail || '');
  }

  get completionScore(): number {
    const fields = ['description', 'contactPerson', 'website', 'phone', 'officialEmail', 'establishedDate'];
    const filledCount = fields.filter(f => !!(this.editData as any)[f]).length;
    return Math.round((filledCount / fields.length) * 100);
  }

  private triggerError(msg: string): void {
    this.errorMessage = msg;
    this.showError = true;
    setTimeout(() => this.showError = false, 4000);
  }
}
