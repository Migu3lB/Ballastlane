import type { TaskItem } from '../../types'
import { Badge } from '../UI/Badge'
import { Button } from '../UI/Button'
import styles from './TaskCard.module.css'

interface TaskCardProps {
  task: TaskItem
  onEdit: (task: TaskItem) => void
  onDelete: (task: TaskItem) => void
}

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString('en-US', {
    month: 'short',
    day: 'numeric',
    year: 'numeric',
  })
}

function isOverdue(dueDate: string, status: string) {
  return new Date(dueDate) < new Date() && status !== 'Completed' && status !== 'Cancelled'
}

export function TaskCard({ task, onEdit, onDelete }: TaskCardProps) {
  return (
    <div className={styles.card}>
      <div className={styles.header}>
        <span className={styles.title}>{task.title}</span>
        <Badge status={task.status} />
      </div>
      {task.description && <p className={styles.description}>{task.description}</p>}
      <div className={styles.meta}>
        <span className={`${styles.dueDate} ${isOverdue(task.dueDate, task.status) ? styles.overdue : ''}`}>
          Due: {formatDate(task.dueDate)}
        </span>
        <div className={styles.actions}>
          <Button variant="secondary" onClick={() => onEdit(task)}>Edit</Button>
          <Button variant="danger" onClick={() => onDelete(task)}>Delete</Button>
        </div>
      </div>
    </div>
  )
}
