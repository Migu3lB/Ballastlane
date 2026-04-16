import type { TaskStatus } from '../../types'
import styles from './Badge.module.css'

const statusLabels: Record<TaskStatus, string> = {
  Pending: 'Pending',
  InProgress: 'In Progress',
  Completed: 'Completed',
  Cancelled: 'Cancelled',
}

const statusStyles: Record<TaskStatus, string> = {
  Pending: styles.pending,
  InProgress: styles.inProgress,
  Completed: styles.completed,
  Cancelled: styles.cancelled,
}

interface BadgeProps {
  status: TaskStatus
}

export function Badge({ status }: BadgeProps) {
  return (
    <span className={`${styles.badge} ${statusStyles[status]}`}>
      {statusLabels[status]}
    </span>
  )
}
