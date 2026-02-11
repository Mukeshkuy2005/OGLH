// src/app/core/api/models/course.model.ts
export interface Course {
  image: string;        // image path (used in your array)
  title: string;        // course title
  description: string;  // short description
  tag: string;          // tag like "Gamified Modules"
  grade: string;        // "6-8", "9-10", "11-12"
}
