import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { map, Observable } from 'rxjs';

import {
  GenerateDeviceDescriptionPayload,
  GenerateDeviceDescriptionResponse,
} from '../models/ai.model';
import { Device, DevicePayload } from '../models/device.model';
import { AuthResponse, LoginPayload, RegisterPayload } from '../models/auth.model';
import { User } from '../models/user.model';

@Injectable({ providedIn: 'root' })
export class DeviceManagementApiService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = 'http://localhost:5211/api';

  register(payload: RegisterPayload): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiBaseUrl}/auth/register`, payload);
  }

  login(payload: LoginPayload): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiBaseUrl}/auth/login`, payload);
  }

  getDevices(): Observable<Device[]> {
    return this.http.get<Device[]>(`${this.apiBaseUrl}/devices`, this.withAuth());
  }

  searchDevices(query: string): Observable<Device[]> {
    return this.http.get<Device[]>(
      `${this.apiBaseUrl}/devices/search?query=${encodeURIComponent(query)}`,
      this.withAuth(),
    );
  }

  getUsers(): Observable<User[]> {
    return this.http.get<User[]>(`${this.apiBaseUrl}/users`, this.withAuth());
  }

  createDevice(payload: DevicePayload): Observable<Device> {
    return this.http.post<Device>(`${this.apiBaseUrl}/devices`, payload, this.withAuth());
  }

  updateDevice(deviceId: string, payload: DevicePayload): Observable<Device | null> {
    return this.http
      .put<void>(`${this.apiBaseUrl}/devices/${deviceId}`, payload, this.withAuth())
      .pipe(map(() => null));
  }

  deleteDevice(deviceId: string): Observable<void> {
    return this.http.delete<void>(`${this.apiBaseUrl}/devices/${deviceId}`, this.withAuth());
  }

  assignToMe(deviceId: string): Observable<void> {
    return this.http.post<void>(
      `${this.apiBaseUrl}/devices/${deviceId}/assign`,
      {},
      this.withAuth(),
    );
  }

  unassignFromMe(deviceId: string): Observable<void> {
    return this.http.post<void>(
      `${this.apiBaseUrl}/devices/${deviceId}/unassign`,
      {},
      this.withAuth(),
    );
  }

  generateDeviceDescription(
    payload: GenerateDeviceDescriptionPayload,
  ): Observable<GenerateDeviceDescriptionResponse> {
    return this.http.post<GenerateDeviceDescriptionResponse>(
      `${this.apiBaseUrl}/ai/device-description`,
      payload,
      this.withAuth(),
    );
  }

  private withAuth(): { headers: HttpHeaders } {
    const token = localStorage.getItem('dm_token') ?? '';
    return {
      headers: new HttpHeaders({
        Authorization: `Bearer ${token}`,
      }),
    };
  }
}
