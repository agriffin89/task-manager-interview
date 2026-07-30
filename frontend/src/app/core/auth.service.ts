import { Injectable, inject } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { tap } from "rxjs";
import { AuthResponse } from "./models";

@Injectable({ providedIn: "root" })
export class AuthService {
  private http = inject(HttpClient);
  private api = "http://localhost:5050/api/auth";

  login(username: string, password: string) {
    return this.http
      .post<AuthResponse>(`${this.api}/login`, { username, password })
      .pipe(tap((r) => localStorage.setItem("token", r.token)));
  }

  register(username: string, password: string) {
    return this.http
      .post<AuthResponse>(`${this.api}/register`, { username, password })
      .pipe(tap((r) => localStorage.setItem("token", r.token)));
  }

  logout() {
    localStorage.removeItem("token");
  }

  get token() {
    return localStorage.getItem("token");
  }

  get isLoggedIn() {
    return !!this.token;
  }
}
