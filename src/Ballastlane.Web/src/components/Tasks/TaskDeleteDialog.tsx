import type { TaskItem } from '../../types'
import { Modal } from '../UI/Modal'
import { Button } from '../UI/Button'
import styles from './TaskForm.module.css'

interface TaskDeleteDialogProps {
  task: TaskItem
  onConfirm: () => Promise<void>
  onCancel: () => void
}

export function TaskDeleteDialog({ task, onConfirm, onCancel }: TaskDeleteDialogProps) {
  return (
    <Modal title="Delete Task" onClose={onCancel}>
      <p>Are you sure you want to delete "{task.title}"? This action cannot be undone.</p>
      <div className={styles.actions}>
        <Button variant="secondary" onClick={onCancel}>Cancel</Button>
        <Button variant="danger" onClick={onConfirm}>Delete</Button>
      </div>
    </Modal>
  )
}
