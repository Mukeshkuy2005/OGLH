import { Routes } from '@angular/router';
import { HomeComponent } from './home/home.component';
import { AboutComponent } from './about/about.component';
import { CoursesComponent } from './courses/courses.component';

import { ContactComponent } from './contact/contact.component';
import { LoginComponent } from './login/login.component';

export const PUBLIC_ROUTES: Routes = [
  { path: '', component: HomeComponent },
  { path: 'about', component: AboutComponent },
  { path: 'courses', component: CoursesComponent },
 
  { path: 'contact', component: ContactComponent },
  { path: 'login', component: LoginComponent },
];
