import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MyDownloadsService, Lesson } from './my-downloads.service';

@Component({
  selector: 'app-my-downloads',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './my-downloads.component.html',
  styleUrls: ['./my-downloads.component.scss']
})
export class MyDownloadsComponent implements OnInit {
  lessons: Lesson[] = [];
  menuOpen = false;

  constructor(private MydownloadsService: MyDownloadsService) {}

  ngOnInit(): void {
    this.MydownloadsService.getLessons().subscribe(data => {
      this.lessons = data;
    });
  }

  toggleMenu() {
    this.menuOpen = !this.menuOpen;
  }

  downloadLesson(id: number) {
    this.MydownloadsService.markDownloaded(id);
    this.lessons = [...this.lessons]; // trigger change detection
  }
}
