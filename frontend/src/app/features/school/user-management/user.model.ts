export type Role = 'Teacher' | 'Student' | 'Admin';

export interface User {
  id: number;
  name: string;
  email?: string;      // Gmail / email address
  role: Role;
  class?: string;      // display name e.g. "Class 10-A"
  section?: string;    // "A", "B", "C"
}
