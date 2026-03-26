import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-settings',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './settings.component.html',
  styleUrl: './settings.component.scss'
})
export class SettingsComponent {
  profile = {
    name: 'John Doe',
    email: 'john.doe@student.in',
    grade: 'Grade 8-A',
    joined: 'January 2025'
  };

  preferences = {
    audioNarration: true,
    emailNotifications: false,
    publicProfile: true,
    darkMode: false
  };

  saveSettings() {
    alert('Settings saved successfully!');
  }
}
