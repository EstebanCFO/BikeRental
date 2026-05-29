import { useState } from 'react';
import { registerUser } from '../services/authService';
import type { RegisterRequest, RegisterResponse } from '../types/auth';

interface UseRegisterState {
  loading: boolean;
  error: string | null;
  success: RegisterResponse | null;
}

export function useRegister() {
  const [state, setState] = useState<UseRegisterState>({
    loading: false,
    error: null,
    success: null,
  });

  const register = async (data: RegisterRequest) => {
    setState({ loading: true, error: null, success: null });
    try {
      const result = await registerUser(data);
      setState({ loading: false, error: null, success: result });
    } catch (err) {
      const message = err instanceof Error ? err.message : 'Error desconocido.';
      setState({ loading: false, error: message, success: null });
    }
  };

  return { ...state, register };
}
