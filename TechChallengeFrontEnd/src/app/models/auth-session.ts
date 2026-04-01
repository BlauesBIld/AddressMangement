export interface AuthSession {
  username: string;
  role: 'admin' | 'user' | 'guest';
  token: string;
}
