import { useState } from 'react'
import type { TaskItem, TaskStatus } from '../types'
import { useTasks } from '../hooks/useTasks'
import { TaskList } from '../components/Tasks/TaskList'
import { TaskForm } from '../components/Tasks/TaskForm'
import { TaskDeleteDialog } from '../components/Tasks/TaskDeleteDialog'
import { Modal } from '../components/UI/Modal'
import { Button } from '../components/UI/Button'
import styles from './TasksPage.module.css'

type ModalState =
  | { type: 'closed' }
  | { type: 'create' }
  | { type: 'edit'; task: TaskItem }
  | { type: 'delete'; task: TaskItem }

export function TasksPage() {
  const { tasks, loading, error, createTask, updateTask, deleteTask } = useTasks()
  const [modal, setModal] = useState<ModalState>({ type: 'closed' })

  const closeModal = () => setModal({ type: 'closed' })

  const handleCreate = async (data: { title: string; description: string; dueDate: string }) => {
    await createTask(data)
    closeModal()
  }

  const handleUpdate = async (data: { title: string; description: string; status?: TaskStatus; dueDate: string }) => {
    if (modal.type !== 'edit') return
    await updateTask(modal.task.id, {
      title: data.title,
      description: data.description,
      status: data.status!,
      dueDate: data.dueDate,
    })
    closeModal()
  }

  const handleDelete = async () => {
    if (modal.type !== 'delete') return
    await deleteTask(modal.task.id)
    closeModal()
  }

  return (
    <main className={styles.container}>
      <div className={styles.toolbar}>
        <h1 className={styles.title}>My Tasks</h1>
        <Button onClick={() => setModal({ type: 'create' })}>New Task</Button>
      </div>

      {error && <div className={styles.errorBanner}>{error}</div>}

      <TaskList
        tasks={tasks}
        loading={loading}
        onEdit={(task) => setModal({ type: 'edit', task })}
        onDelete={(task) => setModal({ type: 'delete', task })}
      />

      {modal.type === 'create' && (
        <Modal title="New Task" onClose={closeModal}>
          <TaskForm onSubmit={handleCreate} onCancel={closeModal} />
        </Modal>
      )}

      {modal.type === 'edit' && (
        <Modal title="Edit Task" onClose={closeModal}>
          <TaskForm task={modal.task} onSubmit={handleUpdate} onCancel={closeModal} />
        </Modal>
      )}

      {modal.type === 'delete' && (
        <TaskDeleteDialog task={modal.task} onConfirm={handleDelete} onCancel={closeModal} />
      )}
    </main>
  )
}
