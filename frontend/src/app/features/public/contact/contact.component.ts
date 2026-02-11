import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink, RouterModule } from '@angular/router';

@Component({
  selector: 'app-contact',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './contact.component.html',
  styleUrls: ['./contact.component.scss']
})
export class ContactComponent {
  name: string = '';
  email: string = '';
  message: string = '';
  formMessage: string = '';
  messageColor: string = '';
  isSending = false;

  onSubmit() {
    if (!this.name || !this.email || !this.message) {
      this.formMessage = '⚠️ Please fill in all fields before submitting.';
      this.messageColor = 'red';
      return;
    }

    this.isSending = true;
    this.formMessage = 'Sending...';
    this.messageColor = '#2a5bd7';

    setTimeout(() => {
      this.formMessage = '✅ Message sent successfully! We’ll get back soon.';
      this.messageColor = 'green';
      this.isSending = false;

      this.name = '';
      this.email = '';
      this.message = '';
    }, 1200);
  }
}
