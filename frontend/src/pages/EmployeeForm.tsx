import React, { useState, useEffect } from 'react';
import {
    Box, Button, Container, Paper, TextField, Typography,
    MenuItem, Grid, IconButton
} from '@mui/material';
import { useNavigate, useParams } from 'react-router-dom';
import DeleteIcon from '@mui/icons-material/Delete';
import AddCircleOutlineIcon from '@mui/icons-material/AddCircleOutline';
import api from '../services/api';
import { toast } from 'react-toastify';

export default function EmployeeForm() {
    const { id } = useParams();
    const navigate = useNavigate();
    const isEditing = !!id;
    const [loading, setLoading] = useState(false);
    const [managers, setManagers] = useState<{ id: string; firstName: string; lastName: string }[]>([]);

    const [formData, setFormData] = useState({
        firstName: '',
        lastName: '',
        email: '',
        docNumber: '',
        birthDate: '',
        role: 1,
        managerId: '',
        password: '',
        phones: ['']
    });

    useEffect(() => {
        loadManagers();
        if (isEditing) {
            loadEmployee();
        }
    }, [id]);

    const loadManagers = async () => {
        try {
            const { data } = await api.get('/employees');
            const validManagers = id ? data.filter((m: any) => m.id !== id) : data;
            setManagers(validManagers);
        } catch (error) {
            console.error(error);
        }
    };

    const loadEmployee = async () => {
        try {
            const { data } = await api.get(`/employees/${id}`);

            let loadedPhones = [''];
            if (data.phones && Array.isArray(data.phones) && data.phones.length > 0) {
                loadedPhones = data.phones.map((p: any) => {
                    if (typeof p === 'string') return p;
                    if (typeof p === 'object' && p !== null) {
                        return p.number || p.Number || p.value || '';
                    }
                    return '';
                });
            }
            if (loadedPhones.length === 0) loadedPhones = [''];

            setFormData({
                firstName: data.firstName || '',
                lastName: data.lastName || '',
                email: data.email?.address || data.email || '',
                docNumber: data.docNumber?.value || data.docNumber || '',
                birthDate: data.birthDate ? data.birthDate.split('T')[0] : '',
                role: data.role,
                managerId: data.managerId || '',
                password: '',
                phones: loadedPhones
            });
        } catch (error) {
            navigate('/dashboard');
        }
    };

    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        setFormData({ ...formData, [e.target.name]: e.target.value });
    };

    const handlePhoneChange = (index: number, value: string) => {
        const newPhones = [...formData.phones];
        newPhones[index] = value;
        setFormData({ ...formData, phones: newPhones });
    };

    const addPhoneField = () => {
        setFormData({ ...formData, phones: [...formData.phones, ''] });
    };

    const removePhoneField = (index: number) => {
        if (formData.phones.length === 1) {
            const newPhones = [...formData.phones];
            newPhones[0] = '';
            setFormData({ ...formData, phones: newPhones });
            return;
        }
        const newPhones = formData.phones.filter((_, i) => i !== index);
        setFormData({ ...formData, phones: newPhones });
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setLoading(true);

        const validPhones = formData.phones.filter(p => p.trim() !== '');

        if (validPhones.length === 0) {
            toast.warning("Adicione pelo menos um telefone.");
            setLoading(false);
            return;
        }

        const payload = {
            id: isEditing ? id : undefined,
            ...formData,
            phones: validPhones,
            managerId: formData.managerId === '' ? null : formData.managerId
        };

        if (isEditing && !payload.password) delete (payload as any).password;

        try {
            if (isEditing) {
                await api.put(`/employees/${id}`, payload);
                toast.success('Atualizado com sucesso!');
            } else {
                await api.post('/employees', payload);
                toast.success('Criado com sucesso!');
            }
            navigate('/dashboard');
        } catch (error) {
            console.error(error);
        } finally {
            setLoading(false);
        }
    };

    return (
        <Container maxWidth="md" sx={{ mt: 4 }}>
            <Paper sx={{ p: 4 }}>
                <Typography variant="h5" mb={3}>
                    {isEditing ? 'Editar Colaborador' : 'Novo Colaborador'}
                </Typography>
                <Box component="form" onSubmit={handleSubmit}>
                    <Grid container spacing={2}>

                        {/* --- DADOS PESSOAIS --- */}
                        <Grid item xs={12} sm={6}>
                            <TextField fullWidth required label="Nome" name="firstName" value={formData.firstName} onChange={handleChange} />
                        </Grid>
                        <Grid item xs={12} sm={6}>
                            <TextField fullWidth required label="Sobrenome" name="lastName" value={formData.lastName} onChange={handleChange} />
                        </Grid>
                        <Grid item xs={12}>
                            <TextField fullWidth required label="Email" type="email" name="email" value={formData.email} onChange={handleChange} />
                        </Grid>
                        <Grid item xs={12} sm={4}>
                            <TextField fullWidth label={isEditing ? "Nova Senha (Opcional)" : "Senha Inicial"} name="password" type="password" value={formData.password} onChange={handleChange} />
                        </Grid>
                        <Grid item xs={12} sm={4}>
                            <TextField fullWidth required label="CPF" name="docNumber" value={formData.docNumber} onChange={handleChange} />
                        </Grid>
                        <Grid item xs={12} sm={4}>
                            <TextField fullWidth required label="Data de Nascimento" type="date" name="birthDate" InputLabelProps={{ shrink: true }} value={formData.birthDate} onChange={handleChange} />
                        </Grid>

                        <Grid item xs={12}>
                            <Box sx={{ my: 2, borderBottom: '1px solid #e0e0e0' }} />
                        </Grid>

                        <Grid item xs={12} md={6}>
                            {formData.phones.map((phone, index) => (
                                <Grid container spacing={1} key={index} sx={{ mb: 1 }}>
                                    <Grid item xs={10}>
                                        <TextField
                                            fullWidth
                                            size="small"
                                            required
                                            label="Telefone"
                                            placeholder="(11) 99999-9999"
                                            value={phone}
                                            onChange={(e) => handlePhoneChange(index, e.target.value)}
                                        />
                                    </Grid>
                                    <Grid item xs={2}>
                                        <IconButton onClick={() => removePhoneField(index)} color="error" size="small">
                                            <DeleteIcon />
                                        </IconButton>
                                    </Grid>
                                </Grid>
                            ))}
                            <Button
                                variant="outlined"
                                size="small"
                                onClick={addPhoneField}
                                startIcon={<AddCircleOutlineIcon />}
                                sx={{ mt: 1 }}
                            >
                                Adicionar
                            </Button>
                        </Grid>

                        <Grid item xs={12} md={6}>
                            <Grid container spacing={2}>
                                <Grid item xs={12}>
                                    <TextField
                                        select
                                        fullWidth
                                        label="Cargo"
                                        name="role"
                                        value={formData.role}
                                        onChange={handleChange}
                                        size="small"
                                    >
                                        <MenuItem value={1}>Analista</MenuItem>
                                        <MenuItem value={2}>Gerente</MenuItem>
                                        <MenuItem value={3}>Diretor</MenuItem>
                                    </TextField>
                                </Grid>
                                <Grid item xs={12}>
                                    <TextField
                                        select
                                        fullWidth
                                        label="Gestor (Opcional)"
                                        name="managerId"
                                        value={formData.managerId}
                                        onChange={handleChange}
                                        size="small"
                                        sx={{ minWidth: '200px' }}
                                    >
                                        <MenuItem value="">
                                            <em>Nenhum</em>
                                        </MenuItem>
                                        {managers.map((manager) => (
                                            <MenuItem key={manager.id} value={manager.id}>
                                                {manager.firstName} {manager.lastName}
                                            </MenuItem>
                                        ))}
                                    </TextField>
                                </Grid>
                            </Grid>
                        </Grid>

                    </Grid>
                    <Box sx={{ mt: 4, display: 'flex', justifyContent: 'flex-end', gap: 2 }}>
                        <Button onClick={() => navigate('/dashboard')}>Cancelar</Button>
                        <Button type="submit" variant="contained" disabled={loading}>Salvar</Button>
                    </Box>
                </Box>
            </Paper>
        </Container>
    );
}