import { useState, useEffect, useCallback } from 'react'
import api from '../api/axiosInstance'
import type { TaskItem, CreateTaskRequest, UpdateTaskRequest } from '../types'

export function useTasks() {
  const [tasks, setTasks] = useState<TaskItem[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const fetchTasks = useCallback(async () => {
    try {
      setLoading(true)
      setError(null)
      const response = await api.get<TaskItem[]>('/tasks')
      setTasks(response.data)
    } catch {
      setError('Failed to load tasks')
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    fetchTasks()
  }, [fetchTasks])

  const createTask = async (data: CreateTaskRequest) => {
    const response = await api.post<TaskItem>('/tasks', data)
    setTasks((prev) => [response.data, ...prev])
    return response.data
  }

  const updateTask = async (id: string, data: UpdateTaskRequest) => {
    const response = await api.put<TaskItem>(`/tasks/${id}`, data)
    setTasks((prev) => prev.map((t) => (t.id === id ? response.data : t)))
    return response.data
  }

  const deleteTask = async (id: string) => {
    await api.delete(`/tasks/${id}`)
    setTasks((prev) => prev.filter((t) => t.id !== id))
  }

  return { tasks, loading, error, createTask, updateTask, deleteTask, refetch: fetchTasks }
}
