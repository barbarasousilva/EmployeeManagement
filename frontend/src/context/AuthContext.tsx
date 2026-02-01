import { createContext, useState, useEffect, ReactNode, useContext } from 'react';
import api from '../services/api';
import type { LoginRequest, LoginResponse } from '../types';
import { toast } from 'react-toastify'; // Alerta bonito

interface AuthContextData {
    isAuthenticated: boolean;
    login: (credentials: LoginRequest) => Promise<void>;
    logout: () => void;
}

const AuthContext = createContext<AuthContextData>({} as AuthContextData);

export const AuthProvider = ({ children }: { children: ReactNode }) => {
    const [isAuthenticated, setIsAuthenticated] = useState(false);

    useEffect(() => {
        const token = localStorage.getItem('token');
        if (token) {
            setIsAuthenticated(true);
        }
    }, []);

    const login = async ({ email, password }: LoginRequest) => {
        try {
            const response = await api.post<LoginResponse>('/auth/login', { email, password });

            const { token } = response.data;

            localStorage.setItem('token', token);
            localStorage.setItem('user_email', email);

            setIsAuthenticated(true);

            toast.success('Login realizado com sucesso!');
        } catch (error) {
            toast.error('Email ou senha inválidos.');
            throw error;
        }
    };

    const logout = () => {
        localStorage.removeItem('token');
        localStorage.removeItem('user_email');
        setIsAuthenticated(false);
    };

    return (
        <AuthContext.Provider value={{ isAuthenticated, login, logout }}>
            {children}
        </AuthContext.Provider>
    );
};

export const useAuth = () => useContext(AuthContext);