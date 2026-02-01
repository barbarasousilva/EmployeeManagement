export interface User {
    id: string;
    firstName: string;
    lastName: string;
    email: string;
    role: number;
}

export interface LoginRequest {
    email: string;
    password: string;
}

export interface LoginResponse {
    email: string;
    token: string;
}

export interface CreateEmployeeDTO {
    firstName: string;
    lastName: string;
    email: string;
    docNumber: string;
    birthDate: string;
    role: number;
    password: string;
    phones: string[];
    managerId?: string;
}