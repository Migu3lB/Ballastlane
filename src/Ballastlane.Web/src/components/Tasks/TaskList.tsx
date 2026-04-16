import type { TaskItem } from '../../types'
import { TaskCard } from './TaskCard'
import styles from './TaskList.module.css'

interface TaskListProps {
  tasks: TaskItem[]
  loading: boolean
  onEdit: (task: TaskItem) => void
  onDelete: (task: TaskItem) => void
}

export function TaskList({ tasks, loading, onEdit, onDelete }: TaskListProps) {
  if (loading) return <p className={styles.loading}>Loading tasks...</p>

  if (tasks.length === 0) return <p className={styles.empty}>No tasks yet. Create one to get started.</p>

  return (
    <div className={styles.grid}>
      {tasks.map((task) => (
        <TaskCard key={task.id} task={task} onEdit={onEdit} onDelete={onDelete} />
      ))}
    </div>
  )
}
