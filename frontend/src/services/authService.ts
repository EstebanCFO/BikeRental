import type { RegisterRequest, RegisterResponse } from '../types/auth';

const API_BASE_URL = 'http://localhost:5000/api';

export async function registerUser(data: RegisterRequest): Promise<RegisterResponse> {
  const response = await fetch(`${API_BASE_URL}/auth/register`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  });

  if (response.status === 409) {
    throw new Error('El email ya está registrado.');
  }

  if (response.status === 400) {
    const body = await response.json();
    throw new Error(body.error || 'Datos inválidos.');
  }

  if (!response.ok) {
    throw new Error('Error al registrarse. Intentá más tarde.');
  }

  return response.json() as Promise<RegisterResponse>;
}
