import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ApiService {
  constructor(private http: HttpClient) {}
  baseUrl(): string { return environment.apiBaseUrl; }
  get<T>(url: string, params?: any) { return this.http.get<T>(`${this.baseUrl()}${url}`, { params }); }
  post<T>(url: string, body: any) { return this.http.post<T>(`${this.baseUrl()}${url}`, body); }
  put<T>(url: string, body: any) { return this.http.put<T>(`${this.baseUrl()}${url}`, body); }
  delete<T>(url: string) { return this.http.delete<T>(`${this.baseUrl()}${url}`); }
}
