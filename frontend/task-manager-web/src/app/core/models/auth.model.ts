export interface AuthResponse {
  userId: string;
  email: string;
  displayName: string;
  token: string;
  expiresAtUtc: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  displayName: string;
  password: string;
}

export interface CurrentUser {
  userId: string;
  email: string;
  displayName: string;
}
