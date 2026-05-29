import { useState } from 'react';
import { useRegister } from '../hooks/useRegister';
import styles from './RegisterForm.module.css';

interface FormErrors {
  name?: string;
  email?: string;
  password?: string;
}

export function RegisterForm() {
  const [name, setName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [fieldErrors, setFieldErrors] = useState<FormErrors>({});

  const { loading, error, success, register } = useRegister();

  const validate = (): boolean => {
    const errors: FormErrors = {};
    if (!name.trim()) errors.name = 'El nombre es obligatorio.';
    if (!email.trim()) errors.email = 'El email es obligatorio.';
    else if (!email.includes('@')) errors.email = 'El email no tiene un formato válido.';
    if (!password.trim()) errors.password = 'El password es obligatorio.';
    setFieldErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!validate()) return;
    register({ name, email, password });
  };

  if (success) {
    return (
      <div className={styles.successMessage} role="alert">
        ✅ ¡Registro exitoso! Bienvenido/a, <strong>{success.name}</strong>.
      </div>
    );
  }

  return (
    <form className={styles.form} onSubmit={handleSubmit} noValidate>
      {error && (
        <div className={styles.serverError} role="alert">
          {error}
        </div>
      )}

      <div className={styles.field}>
        <label className={styles.label} htmlFor="name">Nombre</label>
        <input
          id="name"
          className={`${styles.input} ${fieldErrors.name ? styles.inputError : ''}`}
          type="text"
          value={name}
          onChange={(e) => setName(e.target.value)}
          disabled={loading}
          placeholder="Tu nombre completo"
          aria-describedby={fieldErrors.name ? 'name-error' : undefined}
        />
        {fieldErrors.name && (
          <span id="name-error" className={styles.fieldError} role="alert">
            {fieldErrors.name}
          </span>
        )}
      </div>

      <div className={styles.field}>
        <label className={styles.label} htmlFor="email">Email</label>
        <input
          id="email"
          className={`${styles.input} ${fieldErrors.email ? styles.inputError : ''}`}
          type="email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          disabled={loading}
          placeholder="tu@email.com"
          aria-describedby={fieldErrors.email ? 'email-error' : undefined}
        />
        {fieldErrors.email && (
          <span id="email-error" className={styles.fieldError} role="alert">
            {fieldErrors.email}
          </span>
        )}
      </div>

      <div className={styles.field}>
        <label className={styles.label} htmlFor="password">Password</label>
        <input
          id="password"
          className={`${styles.input} ${fieldErrors.password ? styles.inputError : ''}`}
          type="password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          disabled={loading}
          placeholder="Tu contraseña"
          aria-describedby={fieldErrors.password ? 'password-error' : undefined}
        />
        {fieldErrors.password && (
          <span id="password-error" className={styles.fieldError} role="alert">
            {fieldErrors.password}
          </span>
        )}
      </div>

      <button
        type="submit"
        className={styles.submitButton}
        disabled={loading}
        aria-busy={loading}
      >
        {loading ? 'Registrando...' : 'Crear cuenta'}
      </button>
    </form>
  );
}
