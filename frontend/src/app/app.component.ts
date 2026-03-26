import { Component } from '@angular/core';
import { Router, NavigationEnd, RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { filter } from 'rxjs/operators';

import { NavbarComponent } from './shared/components/navbar/navbar.component';

@Component({
  selector: 'app-root',
  standalone: true,
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss'],
  imports: [CommonModule, RouterOutlet, NavbarComponent],
})
export class AppComponent {
  currentUrl: string = '';

  constructor(private router: Router) {
    this.router.events
      .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
      .subscribe(event => {
        this.currentUrl = event.urlAfterRedirects;
      });
  }

  isPublicRoute(): boolean {
    const url = this.currentUrl || this.router.url;
    // Fallback to location pathname during initial load or refresh if router url is still '/'
    const path = url === '/' && typeof window !== 'undefined' ? window.location.pathname : url;
    
    return !path.startsWith('/school') &&
           !path.startsWith('/teacher') &&
           !path.startsWith('/student');
  }
}
