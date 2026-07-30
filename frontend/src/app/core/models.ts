export type TaskStatus = 0 | 1 | 2;

export interface TaskItem {
  id: number;
  title: string;
  description?: string;
  status: TaskStatus;
  dueDate: string;
}

export interface TaskInput {
  title: string;
  description?: string;
  status: TaskStatus;
  dueDate: string;
}

export interface AuthResponse {
  token: string;
  username: string;
}
