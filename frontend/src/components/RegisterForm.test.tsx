import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { RegisterForm } from './RegisterForm';
import * as authService from '../services/authService';

// Mock del servicio
vi.mock('../services/authService');

describe('RegisterForm', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('renderiza los 3 campos y el botón de submit', () => {
    render(<RegisterForm />);

    expect(screen.getByLabelText('Nombre')).toBeInTheDocument();
    expect(screen.getByLabelText('Email')).toBeInTheDocument();
    expect(screen.getByLabelText('Password')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Crear cuenta' })).toBeInTheDocument();
  });

  it('muestra errores de validación si se envía el formulario vacío', async () => {
    render(<RegisterForm />);

    fireEvent.click(screen.getByRole('button', { name: 'Crear cuenta' }));

    expect(await screen.findByText('El nombre es obligatorio.')).toBeInTheDocument();
    expect(screen.getByText('El email es obligatorio.')).toBeInTheDocument();
    expect(screen.getByText('El password es obligatorio.')).toBeInTheDocument();
  });

  it('muestra error si el email no tiene formato válido', async () => {
    render(<RegisterForm />);

    fireEvent.change(screen.getByLabelText('Nombre'), { target: { value: 'Juan' } });
    fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'noesunemail' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'pass123' } });
    fireEvent.click(screen.getByRole('button', { name: 'Crear cuenta' }));

    expect(await screen.findByText('El email no tiene un formato válido.')).toBeInTheDocument();
  });

  it('deshabilita el botón mientras se procesa el registro', async () => {
    vi.spyOn(authService, 'registerUser').mockImplementation(
      () => new Promise(() => {}) // pendiente indefinido
    );

    render(<RegisterForm />);

    fireEvent.change(screen.getByLabelText('Nombre'), { target: { value: 'Juan' } });
    fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'juan@test.com' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'pass123' } });
    fireEvent.click(screen.getByRole('button', { name: 'Crear cuenta' }));

    await waitFor(() => {
      expect(screen.getByRole('button', { name: 'Registrando...' })).toBeDisabled();
    });
  });

  it('muestra error del servidor cuando el email ya está registrado', async () => {
    vi.spyOn(authService, 'registerUser').mockRejectedValue(
      new Error('El email ya está registrado.')
    );

    render(<RegisterForm />);

    fireEvent.change(screen.getByLabelText('Nombre'), { target: { value: 'Juan' } });
    fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'duplicado@test.com' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'pass123' } });
    fireEvent.click(screen.getByRole('button', { name: 'Crear cuenta' }));

    expect(await screen.findByText('El email ya está registrado.')).toBeInTheDocument();
  });

  it('muestra mensaje de éxito al registrarse correctamente', async () => {
    vi.spyOn(authService, 'registerUser').mockResolvedValue({
      id: 1,
      name: 'Juan Pérez',
      email: 'juan@test.com',
    });

    render(<RegisterForm />);

    fireEvent.change(screen.getByLabelText('Nombre'), { target: { value: 'Juan Pérez' } });
    fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'juan@test.com' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'pass123' } });
    fireEvent.click(screen.getByRole('button', { name: 'Crear cuenta' }));

    // El texto está dividido entre nodo de texto y <strong>, usamos función matcher
    const successAlert = await screen.findByRole('alert');
    expect(successAlert.textContent).toContain('Bienvenido/a, Juan Pérez');
  });
});
