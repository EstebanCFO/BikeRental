import { RegisterForm } from '../components/RegisterForm';
import styles from './RegisterPage.module.css';

export function RegisterPage() {
  return (
    <main className={styles.page}>
      <div className={styles.card}>
        <h1 className={styles.title}>Crear cuenta</h1>
        <p className={styles.subtitle}>Registrate en BikeRental para reservar bicicletas.</p>
        <RegisterForm />
      </div>
    </main>
  );
}
