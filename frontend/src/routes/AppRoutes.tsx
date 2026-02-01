import { Routes, Route, Navigate } from 'react-router-dom';
import Login from '../pages/Login';
import Dashboard from '../pages/Dashboard';
import EmployeeForm from '../pages/EmployeeForm';
import { useAuth } from '../context/AuthContext';

const PrivateRoute = ({ children }: { children: JSX.Element }) => {
    const { isAuthenticated } = useAuth();

    if (!isAuthenticated) {
        return <Navigate to="/" />;
    }

    return children;
};

export function AppRoutes() {
    return (
        <Routes>
            <Route path="/" element={<Login />} />
            <Route path="/dashboard"
                element={
                <PrivateRoute>
                    <Dashboard />
                </PrivateRoute>
                }
            />
            <Route path="/employee/new" element={
                <PrivateRoute>
                    <EmployeeForm />
                </PrivateRoute>
            } />
            <Route path="/employee/edit/:id" element={
                <PrivateRoute>
                    <EmployeeForm />
                </PrivateRoute>
            } />
            <Route path="*" element={<Navigate to="/" />} />
        </Routes>
    );
}