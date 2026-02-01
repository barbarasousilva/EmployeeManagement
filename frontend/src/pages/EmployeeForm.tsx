import React from 'react';
import { useState, useEffect } from 'react';
import {
    Box, Button, Container, Paper, TextField, Typography,
    MenuItem, Grid, CircularProgress
} from '@mui/material';
import { useNavigate, useParams } from 'react-router-dom';
import api from '../services/api';
import { toast } from 'react-toastify';
import type { User, CreateEmployeeDTO } from '../types';

export default function EmployeeForm() {
    const navigate = useNavigate();
    const { id } = useParams();
    const isEditing = !!id;

    const [loading, setLoading] = useState(false);
    const [managers, setManagers] = useState<User[]>([]);

    const [formData, setFormData] = useState<CreateEmployeeDTO>({
        firstName: '',
        lastName: '',
        email: '',
        docNumber: '',
        birthDate: '',
        role: 1,
        password: '',
        phones: [''],
        managerId: ''
    });

    useEffect(() => {
        loadManagers();
        if (isEditing) {
            loadEmployeeData();
        }
    }, [id]);

    const loadManagers = async () => {
        try {
            const response = await api.get<User[]>('/employees');
            const validManagers = response.data.filter(u =>
                (u.role === 2 || u.role === 3) && u.id !== id
            );
            setManagers(validManagers);
        } catch (error) {
            console.error('Erro ao carregar gerentes', error);
        }
    };

    const loadEmployeeData = async () => {
        setLoading(true);
        try {
            const response = await api.get(`/employees/${id}`);
            const data = response.data;

            setFormData({
                firstName: data.firstName,
                lastName: data.lastName,
                email: data.email || '',
                docNumber: data.docNumber || '',
                birthDate: data.birthDate ? data.birthDate.split('T')[0] : '',
                role: data.role,
                password: '',
                phones: data.phones && data.phones.length > 0
                    ? [data.phones[0]]
                    : [''],
                managerId: data.managerId || ''
            });
        } catch (error) {
            toast.error('Erro ao carregar dados.');
            navigate('/dashboard');
        } finally {
            setLoading(false);
        }
    };

    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        setFormData({ ...formData, [e.target.name]: e.target.value });
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setLoading(true);
        try {
            const payload = {
                ...formData,
                phones: [formData.phones[0]],
                managerId: formData.managerId === '' ? null : formData.managerId
            };

            if (isEditing && !payload.password) {
                delete (payload as any).password;
            }

            if (isEditing) {
                await api.put(`/employees/${id}`, payload);
                toast.success('Atualizado com sucesso!');
            } else {
                await api.post('/employees', payload);
                toast.success('Criado com sucesso!');
            }

            navigate('/dashboard');
        } catch (error: any) {
            console.error(error);
            const msg = error.response?.data?.Message || 'Erro ao salvar. Verifique os dados.';
            toast.error(msg);
        } finally {
            setLoading(false);
        }
    };

    return (
        <Container maxWidth="md" sx={{ mt: 4 }}>
            <Paper sx={{ p: 4 }}>
                <Typography variant="h5" gutterBottom>
                    {isEditing ? 'Editar Funcion\u00E1rio' : 'Novo Funcion\u00E1rio'}
                </Typography>

                <Box component="form" onSubmit={handleSubmit} sx={{ mt: 2 }}>
                    <Grid container spacing={2}>
                        <Grid item xs={12} sm={6}>
                            <TextField fullWidth required label="Nome" name="firstName" value={formData.firstName} onChange={handleChange} />
                        </Grid>
                        <Grid item xs={12} sm={6}>
                            <TextField fullWidth required label="Sobrenome" name="lastName" value={formData.lastName} onChange={handleChange} />
                        </Grid>

                        <Grid item xs={12} sm={6}>
                            <TextField fullWidth required type="email" label="Email" name="email" value={formData.email} onChange={handleChange} />
                        </Grid>

                        <Grid item xs={12} sm={6}>
                            <TextField
                                fullWidth
                                required={!isEditing}
                                type="password"
                                label={isEditing ? "Nova Senha (Opcional)" : "Senha Inicial"}
                                name="password"
                                value={formData.password}
                                onChange={handleChange}
                                helperText={isEditing ? "Deixe em branco para manter a atual" : ""}
                            />
                        </Grid>

                        <Grid item xs={12} sm={6}>
                            <TextField
                                fullWidth
                                required
                                label="CPF"
                                name="docNumber"
                                value={formData.docNumber}
                                onChange={handleChange}
                                disabled={isEditing}
                            />
                        </Grid>
                        <Grid item xs={12} sm={6}>
                            <TextField fullWidth required type="date" label="Data de Nascimento" name="birthDate" InputLabelProps={{ shrink: true }} value={formData.birthDate} onChange={handleChange} />
                        </Grid>

                        <Grid item xs={12}>
                            <TextField
                                fullWidth required label="Telefone"
                                value={formData.phones[0]}
                                onChange={(e) => setFormData({ ...formData, phones: [e.target.value] })}
                            />
                        </Grid>

                        <Grid item xs={12} sm={6}>
                            <TextField select fullWidth required label="Cargo" name="role" value={formData.role} onChange={handleChange}>
                                <MenuItem value={1}>Funcion&#225;rio</MenuItem>
                                <MenuItem value={2}>Gerente</MenuItem>
                                <MenuItem value={3}>Diretor</MenuItem>
                            </TextField>
                        </Grid>

                        <Grid item xs={12} sm={6}>
                            <TextField select fullWidth label="Gestor Imediato" name="managerId" value={formData.managerId} onChange={handleChange} helperText="Opcional">
                                <MenuItem value=""><em>Nenhum</em></MenuItem>
                                {managers.map((m) => (
                                    <MenuItem key={m.id} value={m.id}>
                                        {m.firstName} {m.lastName}
                                    </MenuItem>
                                ))}
                            </TextField>
                        </Grid>
                    </Grid>

                    <Box sx={{ mt: 3, display: 'flex', gap: 2, justifyContent: 'flex-end' }}>
                        <Button variant="outlined" onClick={() => navigate('/dashboard')}>Cancelar</Button>
                        <Button type="submit" variant="contained" disabled={loading}>
                            {loading ? <CircularProgress size={24} /> : 'Salvar'}
                        </Button>
                    </Box>
                </Box>
            </Paper>
        </Container>
    );
}