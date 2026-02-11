import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { AuthService, RegisterCredentials } from '../../../core/auth/auth.service';
import { getErrorMessage } from '../../../core/api/error.utils';

interface QuizQuestion {
  q: string;
  options: string[];
  answer: string;
}

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss']
})
export class HomeComponent {
  grades = [6, 7, 8, 9, 10, 11, 12];
  quizzes: Record<number, QuizQuestion[]> = {
  6: [
    { q: 'What is 7 + 5?', options: ['11', '12', '13', '14'], answer: '12' },
    { q: 'Which planet is known as the Red Planet?', options: ['Earth', 'Mars', 'Venus', 'Jupiter'], answer: 'Mars' },
    { q: 'How many sides does a hexagon have?', options: ['5', '6', '7', '8'], answer: '6' }
  ],
  7: [
    { q: 'What is 9 × 6?', options: ['42', '45', '54', '63'], answer: '54' },
    { q: 'Who wrote "Harry Potter"?', options: ['J.K. Rowling', 'C.S. Lewis', 'Mark Twain', 'Enid Blyton'], answer: 'J.K. Rowling' },
    { q: 'What gas do plants release?', options: ['Oxygen', 'Carbon Dioxide', 'Nitrogen', 'Helium'], answer: 'Oxygen' }
  ],
  8: [
    { q: 'What is the square root of 81?', options: ['7', '8', '9', '10'], answer: '9' },
    { q: 'The process of evaporation is part of?', options: ['Water cycle', 'Life cycle', 'Rock cycle', 'Nitrogen cycle'], answer: 'Water cycle' },
    { q: 'Which force pulls objects toward Earth?', options: ['Gravity', 'Friction', 'Magnetism', 'Inertia'], answer: 'Gravity' }
  ],
  9: [
    { q: 'What is the chemical symbol for Sodium?', options: ['Na', 'S', 'So', 'Sn'], answer: 'Na' },
    { q: 'Who proposed the theory of relativity?', options: ['Isaac Newton', 'Albert Einstein', 'Nikola Tesla', 'Stephen Hawking'], answer: 'Albert Einstein' },
    { q: 'Which part of the cell contains genetic material?', options: ['Cytoplasm', 'Nucleus', 'Cell wall', 'Mitochondria'], answer: 'Nucleus' }
  ],
  10: [
    { q: 'What is the value of π (pi) approximately?', options: ['2.14', '3.14', '3.41', '4.13'], answer: '3.14' },
    { q: 'What is the powerhouse of the cell?', options: ['Nucleus', 'Ribosome', 'Mitochondria', 'Chloroplast'], answer: 'Mitochondria' },
    { q: 'In which year did World War II end?', options: ['1940', '1943', '1945', '1950'], answer: '1945' }
  ],
  11: [
    { q: 'What is Newton’s third law of motion?', options: [
        'An object in motion stays in motion', 
        'For every action, there is an equal and opposite reaction', 
        'Force equals mass times acceleration', 
        'Energy cannot be created or destroyed'
      ], 
      answer: 'For every action, there is an equal and opposite reaction' 
    },
    { q: 'Which planet has the most moons?', options: ['Earth', 'Saturn', 'Jupiter', 'Mars'], answer: 'Saturn' },
    { q: 'Who is known as the father of computers?', options: ['Alan Turing', 'Charles Babbage', 'Bill Gates', 'John von Neumann'], answer: 'Charles Babbage' }
  ],
  12: [
    { q: 'What is the derivative of sin(x)?', options: ['cos(x)', '-cos(x)', '-sin(x)', 'tan(x)'], answer: 'cos(x)' },
    { q: 'Which element has the highest atomic number naturally found?', options: ['Uranium', 'Plutonium', 'Osmium', 'Lead'], answer: 'Uranium' },
    { q: 'What is the SI unit of electric current?', options: ['Volt', 'Coulomb', 'Ampere', 'Ohm'], answer: 'Ampere' }
  ]
};


  currentQuiz: QuizQuestion[] | null = null;
  currentQuestion!: QuizQuestion;
  currentIndex = 0;
  score = 0;
  quizEnded = false;
  selectedOption: string | null = null;

  constructor(private fb: FormBuilder, private router: Router, private auth: AuthService) {
      // Initialize forms here so FormBuilder (fb) is available
      this.loginForm = this.fb.group({
        email: ['', [Validators.required, Validators.email]],
        password: ['', Validators.required]
      });

      this.registerForm = this.fb.group({
        name: ['', Validators.required],
        email: ['', [Validators.required, Validators.email]],
        password: ['', Validators.required],
        confirmPassword: ['', Validators.required],
        schoolName: ['']
      });
    }
    // ========================
  // 🧩 LOGIN/REGISTER FORMS
  // ========================
  isFlipped = false;
  loginForm!: FormGroup;
  registerForm!: FormGroup;

  flipCard(): void {
    this.isFlipped = !this.isFlipped;
  }

  onLogin(): void {
    if (!this.loginForm.valid) return;

    const creds = {
      email: this.loginForm.value.email,
      password: this.loginForm.value.password,
      school: ''
    };

    this.auth.login(creds).subscribe({
      next: () => {
        this.router.navigate(['/school-dashboard']);
      },
      error: (err) => {
        console.error('Login failed', err);
        alert(getErrorMessage(err, 'Login failed.'));
      }
    });
  }

  onRegister(): void {
    if (!this.registerForm.valid) return;

    if (this.registerForm.value.password !== this.registerForm.value.confirmPassword) {
      alert('Passwords do not match');
      return;
    }

    const payload: RegisterCredentials = {
      name: this.registerForm.value.name,
      email: this.registerForm.value.email,
      password: this.registerForm.value.password,
      role: 'school' as RegisterCredentials['role'],
      school: this.registerForm.value.schoolName || ''
    };

    this.auth.register(payload).subscribe({
      next: (res) => {
        alert('Registration successful. You can now log in.');
        this.flipCard();
      },
      error: (err) => {
        console.error('Registration failed', err);
        alert(getErrorMessage(err, 'Registration failed.'));
      }
    });
  }

  onGradeChange(event: Event): void {
    const grade = Number((event.target as HTMLSelectElement).value);
    if (!grade || !this.quizzes[grade]) {
      this.currentQuiz = null;
      return;
    }
    this.startQuiz(grade);
  }

  startQuiz(grade: number): void {
    this.currentQuiz = this.quizzes[grade];
    this.currentIndex = 0;
    this.score = 0;
    this.quizEnded = false;
    this.loadQuestion();
  }

  loadQuestion(): void {
    if (this.currentQuiz && this.currentIndex < this.currentQuiz.length) {
      this.currentQuestion = this.currentQuiz[this.currentIndex];
      this.selectedOption = null;
    } else {
      this.quizEnded = true;
    }
  }

  selectOption(option: string): void {
    if (!this.currentQuiz || this.selectedOption) return;
    this.selectedOption = option;

    if (option === this.currentQuestion.answer) this.score++;

    setTimeout(() => {
      this.currentIndex++;
      this.loadQuestion();
    }, 800);
  }

  getOptionClass(option: string): string {
    if (!this.selectedOption) return '';
    if (option === this.currentQuestion.answer && this.selectedOption === option) return 'correct';
    if (this.selectedOption === option && option !== this.currentQuestion.answer) return 'wrong';
    return '';
  }

  restartQuiz(): void {
    if (!this.currentQuiz) return;
    this.currentIndex = 0;
    this.score = 0;
    this.quizEnded = false;
    this.loadQuestion();
  }
}
