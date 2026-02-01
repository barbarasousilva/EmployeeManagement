import axios from 'axios';
import { toast } from 'react-toastify';

const api = axios.create({
    baseURL: 'http://localhost:8080/api',
    headers: {
        'Content-Type': 'application/json',
    },
});

api.interceptors.request.use(
    (config) => {
        const token = localStorage.getItem('token');
        if (token) {
            config.headers.Authorization = `Bearer ${token}`;
        }
        return config;
    },
    (error) => {
        return Promise.reject(error);
    }
);

api.interceptors.response.use(
    (response) => response,
    (error) => {
        if (error.response) {
            const status = error.response.status;
            const msg = error.response.data?.Message || error.response.data?.message || 'Erro desconhecido';

            switch (status) {
                case 401:
                    toast.warning('Sess\u00E3o expirada. Fa\u00E7a login novamente.');
                    localStorage.removeItem('token');
                    localStorage.removeItem('user');
                    window.location.href = '/';
                    break;

                case 403:
                    if (msg && msg !== 'Erro desconhecido') {
                        toast.error(msg);
                    } else {
                        toast.error('ACESSO NEGADO: Você não tem permissão para realizar esta ação.');
                    }
                    break;

                case 404:
                    toast.error('Registro n\u00E3o encontrado.');
                    break;

                case 500:
                    toast.error('Erro interno no servidor.');
                    break;

                case 400:

                    toast.error(msg);
                    break;

                default:
                    toast.error(`Erro: ${msg}`);
            }
        } else if (error.request) {
            toast.error('Sem conex\u00E3o com o servidor.');
        } else {
            toast.error('Erro ao configurar a requisi\u00E7\u00E3o.');
        }

        return Promise.reject(error);
    }
);

export default api;