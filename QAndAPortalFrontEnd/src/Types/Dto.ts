// src/types/dtos.ts
export enum UserRole {
    // set numeric values if your backend uses them, or use strings if backend uses strings
    Admin="Admin",
    User="User"
}

export enum Status {
    None="None",
    Requeste="Requested",
    Approved="Approved",
    Rejected="Rejected",
    Revoked="Revoked"
}

// --------- USER DTOs ----------
export interface CreateUserDto {
    name: string;
    email: string;
    password: string;
}

export interface UpdateUserDto {
    name?: string | null;
    email?: string | null;
    password?: string | null;
}

export interface UserDto {
    userId: number;
    name: string;
    email: string;
    role: UserRole;
    privilege: Status;
    adminStatus: Status;
    // Questions/Answers omitted as per original DTO
}

// --------- AUTH ----------

export interface LoginDto {
    email: string;
    password: string;
}


export interface ApiResponseDto {
    data: AuthResponseDto;
    message: string;
    success: boolean;
}

export interface AuthResponseDto {
    role: string;
    token: string;
    user: UserDto;
}


// --------- QUESTION DTOs ----------
export interface CreateQuestionDto {
    userId: number;
    que: string;
}

export interface UpdateQuestionDto {
    que?: string;
    endQue?: boolean; // default false
}

export interface QuestionDto {
    id: number;
    userId: number;
    que: string;
    endQue: boolean;
}

// --------- ANSWER DTOs ----------
export interface CreateAnswerDto {
    questionId: number;
    userId: number;
    ans: string;
}

export interface UpdateAnswerDto {
    ans: string;
}

export interface AnswerDto {
    id: number;
    questionId: number;
    userId: number;
    ans: string;
}
