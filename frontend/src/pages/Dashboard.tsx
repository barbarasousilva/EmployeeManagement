import { Box, Button, Typography, Container, Paper } from '@mui/material';
import { useAuth } from '../context/AuthContext';
import { useNavigate } from 'react-router-dom';

export default function Dashboard() {
    const { logout } = useAuth();
    const navigate = useNavigate();

    const handleLogout = () => {
        logout();
        navigate('/');
    };

    return (
        <Container maxWidth="lg" sx={{ mt: 4, mb: 4 }}>
            <Paper sx={{ p: 4, display: 'flex', flexDirection: 'column', gap: 2 }}>
                <Typography variant="h4" component="h1" gutterBottom>
                    Dashboard
                </Typography>
                <Typography variant="body1">
                    Bem-vindo ao sistema de gerenciamento de funcionários.
                </Typography>

                <Box>
                    <Button variant="outlined" color="error" onClick={handleLogout}>
                        Sair do Sistema
                    </Button>
                </Box>
            </Paper>
        </Container>
    );
}