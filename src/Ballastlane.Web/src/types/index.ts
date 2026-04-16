export interface TaskItem {
  id: string
  title: string
  description: string
  status: TaskStatus
  dueDate: string
  createdAt: string
  updatedAt: string
}

export type TaskStatus = 'Pending' | 'InProgress' | 'Completed' | 'Cancelled'

export interface CreateTaskRequest {
  title: string
  description: string
  dueDate: string
}

export interface UpdateTaskRequest {
  title: string
  description: string
  status: TaskStatus
  dueDate: string
}

export interface LoginRequest {
  email: string
  password: string
}

export interface RegisterRequest {
  email: string
  password: string
  fullName: string
}

export interface LoginResponse {
  token: string
  email: string
  fullName: string
  expiresAt: string
}

export interface UserResponse {
  id: string
  email: string
  fullName: string
  createdAt: string
}
