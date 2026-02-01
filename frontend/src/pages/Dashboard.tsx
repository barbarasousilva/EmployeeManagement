import { useEffect, useState } from 'react';
import {
    Box,
    Button,
    Container,
    Paper,
    Typography,
    Chip,
    IconButton,
    Dialog,
    DialogTitle,
    DialogContent,
    DialogContentText,
    DialogActions
} from '@mui/material';
import { DataGrid, type GridColDef, type GridRenderCellParams } from '@mui/x-data-grid';
import { useAuth } from '../context/AuthContext';
import { useNavigate } from 'react-router-dom';
import api from '../services/api';
import type { User } from '../types';
import AddIcon from '@mui/icons-material/Add';
import LogoutIcon from '@mui/icons-material/Logout';
import DeleteIcon from '@mui/icons-material/Delete';
import EditIcon from '@mui/icons-material/Edit';
import { toast } from 'react-toastify';

export default function Dashboard() {
    const { logout } = useAuth();
    const navigate = useNavigate();
    const [employees, setEmployees] = useState<User[]>([]);
    const [loading, setLoading] = useState(true);
    const [deleteId, setDeleteId] = useState<string | null>(null);

    useEffect(() => {
        loadEmployees();
    }, []);

    const loadEmployees = async () => {
        setLoading(true);
        try {
            const response = await api.get<User[]>('/employees');
            setEmployees(response.data);
        } catch (error) {
            toast.error('Erro ao carregar lista.');
        } finally {
            setLoading(false);
        }
    };

    const handleDeleteClick = (id: string) => setDeleteId(id);

    const confirmDelete = async () => {
        if (!deleteId) return;
        try {
            await api.delete(`/employees/${deleteId}`);
            toast.success('Funcion\u00E1rio removido!');
            loadEmployees();
        } catch (error: any) {
            const msg = error.response?.data?.Message || 'Erro ao deletar.';
            toast.error(msg);
        } finally {
            setDeleteId(null);
        }
    };

    const handleLogout = () => {
        logout();
        navigate('/');
    };

    const columns: GridColDef[] = [
        { field: 'firstName', headerName: 'Nome', flex: 1 },
        { field: 'lastName', headerName: 'Sobrenome', flex: 1 },
        {
            field: 'email',
            headerName: 'Email',
            flex: 1.5,
            valueGetter: (value: any, row: any) => {
                return row.email?.address || row.email || '';
            }
        },
        {
            field: 'role',
            headerName: 'Cargo',
            flex: 1,
            renderCell: (params) => {
                const roles: { [key: number]: string } = { 1: 'Funcion\u00E1rio', 2: 'Gerente', 3: 'Diretor' };
                const colors: { [key: number]: "default" | "info" | "warning" | "error" } = { 1: 'info', 2: 'warning', 3: 'error' };
                return <Chip label={roles[params.value] || 'Desconhecido'} color={colors[params.value] || 'default'} size="small" />;
            }
        },
        {
            field: 'actions',
            headerName: 'A\u00E7\u00F5es',
            width: 120,
            sortable: false,
            renderCell: (params: GridRenderCellParams) => (
                <Box>
                    <IconButton color="primary" onClick={() => navigate(`/employee/edit/${params.row.id}`)}>
                        <EditIcon />
                    </IconButton>

                    <IconButton color="error" onClick={() => handleDeleteClick(params.row.id)}>
                        <DeleteIcon />
                    </IconButton>
                </Box>
            )
        }
    ];

    return (
        <Container maxWidth="lg" sx={{ mt: 4, mb: 4 }}>
            <Paper sx={{ p: 4, display: 'flex', flexDirection: 'column', gap: 3 }}>

                <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                    <Typography variant="h4" component="h1">Funcion&#225;rios</Typography>

                    <Box sx={{ gap: 2, display: 'flex' }}>
                        <Button variant="contained" startIcon={<AddIcon />} onClick={() => navigate('/employee/new')}>
                            Novo
                        </Button>
                        <Button variant="outlined" color="error" startIcon={<LogoutIcon />} onClick={handleLogout}>
                            Sair
                        </Button>
                    </Box>
                </Box>

                <Box sx={{ height: 400, width: '100%' }}>
                    <DataGrid
                        rows={employees}
                        columns={columns}
                        loading={loading}
                        initialState={{ pagination: { paginationModel: { pageSize: 5 } } }}
                        pageSizeOptions={[5, 10, 25]}
                        disableRowSelectionOnClick
                    />
                </Box>
            </Paper>

            <Dialog open={!!deleteId} onClose={() => setDeleteId(null)}>
                <DialogTitle>Confirmar Exclus&#227;o</DialogTitle>
                <DialogContent>
                    <DialogContentText>
                        Tem certeza? Essa a&#231;&#227;o n&#227;o pode ser desfeita.
                    </DialogContentText>
                </DialogContent>
                <DialogActions>
                    <Button onClick={() => setDeleteId(null)}>Cancelar</Button>
                    <Button onClick={confirmDelete} color="error" autoFocus>
                        Deletar
                    </Button>
                </DialogActions>
            </Dialog>
        </Container>
    );
}