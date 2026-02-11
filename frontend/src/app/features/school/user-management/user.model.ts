export type Role = 'Teacher' | 'Student' | 'Admin';

export interface User {
  id: number;
  name: string;
  role: Role;
  class?: string;
}
