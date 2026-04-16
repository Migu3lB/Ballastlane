import { Link } from 'react-router-dom'
import styles from './LoginPage.module.css'

export function NotFoundPage() {
  return (
    <div className={styles.container}>
      <div className={styles.card}>
        <h1 className={styles.title}>404</h1>
        <p className={styles.footer}>
          Page not found. <Link to="/">Go home</Link>
        </p>
      </div>
    </div>
  )
}
