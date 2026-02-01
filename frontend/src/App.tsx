import { BrowserRouter } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import { AppRoutes } from './routes/AppRoutes';
import { ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';
import { CssBaseline, ThemeProvider, createTheme } from '@mui/material';

const theme = createTheme({
    palette: {
        primary: {
            main: '#1976d2',
        },
        background: {
            default: '#f4f6f8',
        },
    },
});

function App() {
    return (
        <ThemeProvider theme={theme}>
            <CssBaseline /> {/* Normaliza o CSS (Reset) */}
            <BrowserRouter>
                <AuthProvider>
                    <AppRoutes />
                    <ToastContainer position="top-right" autoClose={3000} />
                </AuthProvider>
            </BrowserRouter>
        </ThemeProvider>
    );
}

export default App;