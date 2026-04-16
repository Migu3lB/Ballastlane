import { useAuth } from '../../context/AuthContext'
import { Button } from '../UI/Button'
import styles from './Header.module.css'

export function Header() {
  const { user, logout } = useAuth()

  return (
    <header className={styles.header}>
      <div className={styles.inner}>
        <span className={styles.brand}>Ballastlane</span>
        <div className={styles.nav}>
          <span className={styles.userName}>{user?.fullName}</span>
          <Button variant="secondary" onClick={logout}>Logout</Button>
        </div>
      </div>
    </header>
  )
}
