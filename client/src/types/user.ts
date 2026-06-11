export type User = {
    id: string;
    displayName: string;
    token: string;
    email: string;
    imageUrl?: string;
}

export type RegisterCreds = {
    displayName: string;
    email: string;
    password: string;
    confirmPassword: string;
}