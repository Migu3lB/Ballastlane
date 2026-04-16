import { useState, type FormEvent } from 'react'
import type { TaskItem, TaskStatus } from '../../types'
import { Input } from '../UI/Input'
import { Button } from '../UI/Button'
import styles from './TaskForm.module.css'

interface TaskFormProps {
  task?: TaskItem
  onSubmit: (data: { title: string; description: string; status?: TaskStatus; dueDate: string }) => Promise<void>
  onCancel: () => void
}

const statusOptions: { value: TaskStatus; label: string }[] = [
  { value: 'Pending', label: 'Pending' },
  { value: 'InProgress', label: 'In Progress' },
  { value: 'Completed', label: 'Completed' },
  { value: 'Cancelled', label: 'Cancelled' },
]

function toDateInput(iso: string) {
  return new Date(iso).toISOString().split('T')[0]
}

export function TaskForm({ task, onSubmit, onCancel }: TaskFormProps) {
  const [title, setTitle] = useState(task?.title ?? '')
  const [description, setDescription] = useState(task?.description ?? '')
  const [status, setStatus] = useState<TaskStatus>(task?.status ?? 'Pending')
  const [dueDate, setDueDate] = useState(task ? toDateInput(task.dueDate) : '')
  const [error, setError] = useState('')
  const [submitting, setSubmitting] = useState(false)

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault()
    setError('')
    setSubmitting(true)
    try {
      await onSubmit({
        title,
        description,
        ...(task && { status }),
        dueDate: new Date(dueDate + 'T23:59:59Z').toISOString(),
      })
    } catch {
      setError('Failed to save task. Check your input.')
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <form className={styles.form} onSubmit={handleSubmit}>
      {error && <p className={styles.error}>{error}</p>}
      <Input
        label="Title"
        value={title}
        onChange={(e) => setTitle(e.target.value)}
        required
        maxLength={200}
      />
      <div className={styles.field}>
        <label className={styles.label} htmlFor="description">Description</label>
        <textarea
          id="description"
          className={styles.textarea}
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          rows={3}
        />
      </div>
      {task && (
        <div className={styles.field}>
          <label className={styles.label} htmlFor="status">Status</label>
          <select
            id="status"
            className={styles.select}
            value={status}
            onChange={(e) => setStatus(e.target.value as TaskStatus)}
          >
            {statusOptions.map((opt) => (
              <option key={opt.value} value={opt.value}>{opt.label}</option>
            ))}
          </select>
        </div>
      )}
      <Input
        label="Due Date"
        type="date"
        value={dueDate}
        onChange={(e) => setDueDate(e.target.value)}
        required
      />
      <div className={styles.actions}>
        <Button variant="secondary" type="button" onClick={onCancel}>Cancel</Button>
        <Button type="submit" disabled={submitting}>
          {submitting ? 'Saving...' : task ? 'Update' : 'Create'}
        </Button>
      </div>
    </form>
  )
}
