import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { QuizService } from './quiz.service';
import { AuthService } from '../../../core/auth/auth.service';

interface QuizQuestion {
  text: string;
  options: string[];
  correctOptionIndex: number;
}

@Component({
  selector: 'app-quiz',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './quiz.component.html',
  styleUrls: ['./quiz.component.scss']
})
export class QuizComponent implements OnInit, OnDestroy {
  String = String;
  quizTitle = 'Solar Energy';
  currentQuestionIndex = 0;
  selectedOptionIndex = -1;
  score = 0;
  total = 0;
  attempts = 1;
  difficulty = 'Medium';
  timerDisplay = '01:45';
  questions: QuizQuestion[] = [];
  answers: { questionIndex: number; selectedOptionIndex: number }[] = [];
  quizSubmitted = false;

  currentQuestion: QuizQuestion = { text: 'Loading...', options: [], correctOptionIndex: 0 };

  private timeLeft = 105;
  private timer: any;
  private lessonId = 1;
  private classId: number | null = null;

  constructor(
    private quizService: QuizService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit() {
    this.quizService.getQuizQuestions(this.lessonId).subscribe(res => {
      this.questions = (res.questions || []).map((q: any) => ({
        text: q.question || q.text,
        options: q.options || [],
        correctOptionIndex: q.answer ?? q.correctOptionIndex ?? 0
      }));
      this.total = this.questions.length;
      if (this.questions.length > 0) {
        this.currentQuestion = this.questions[0];
      }
    });
    this.startTimer();
  }

  ngOnDestroy() {
    if (this.timer) clearInterval(this.timer);
  }

  startTimer() {
    this.timer = setInterval(() => {
      const minutes = Math.floor(this.timeLeft / 60);
      const seconds = this.timeLeft % 60;
      this.timerDisplay = `${minutes.toString().padStart(2, '0')}:${seconds.toString().padStart(2, '0')}`;
      if (this.timeLeft <= 0) clearInterval(this.timer);
      else this.timeLeft--;
    }, 1000);
  }

  nextQuestion() {
    if (this.selectedOptionIndex >= 0) {
      this.answers.push({ questionIndex: this.currentQuestionIndex, selectedOptionIndex: this.selectedOptionIndex });
      if (this.currentQuestionIndex < this.questions.length - 1) {
        this.currentQuestionIndex++;
        this.currentQuestion = this.questions[this.currentQuestionIndex];
        this.selectedOptionIndex = -1;
      }
    }
  }

  submitQuiz() {
    if (this.selectedOptionIndex >= 0 && !this.answers.some(a => a.questionIndex === this.currentQuestionIndex)) {
      this.answers.push({ questionIndex: this.currentQuestionIndex, selectedOptionIndex: this.selectedOptionIndex });
    }
    this.quizService.submitQuiz(this.lessonId, this.classId, this.answers).subscribe(res => {
      this.score = res.score ?? res.correct ?? 0;
      this.quizSubmitted = true;
      alert(`🎉 Quiz submitted! Score: ${this.score}/${this.total}`);
    });
  }

  retryQuiz() {
    this.currentQuestionIndex = 0;
    this.selectedOptionIndex = -1;
    this.answers = [];
    this.quizSubmitted = false;
    if (this.questions.length > 0) this.currentQuestion = this.questions[0];
  }

  logout() {
    this.router.navigate(['/login']);
  }
}
