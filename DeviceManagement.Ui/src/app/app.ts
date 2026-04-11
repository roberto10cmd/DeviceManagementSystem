import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize, forkJoin } from 'rxjs';

import { AuthResponse } from './models/auth.model';
import { GenerateDeviceDescriptionPayload } from './models/ai.model';
import { Device, DevicePayload } from './models/device.model';
import { User } from './models/user.model';
import { DeviceManagementApiService } from './services/device-management-api.service';

@Component({
  selector: 'app-root',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  private readonly api = inject(DeviceManagementApiService);
  private readonly formBuilder = inject(FormBuilder);

  readonly screen = signal<'login' | 'register' | 'dashboard'>('login');
  readonly authSubmitting = signal(false);
  readonly isAuthenticated = signal(false);
  readonly currentUserId = signal<string | null>(null);
  readonly currentUserEmail = signal<string | null>(null);

  readonly allDevices = signal<Device[]>([]);
  readonly devices = signal<Device[]>([]);
  readonly users = signal<User[]>([]);
  readonly selectedDeviceId = signal<string | null>(null);
  readonly searchQuery = signal('');
  readonly isSearchLoading = signal(false);
  readonly formMode = signal<'create' | 'edit'>('create');
  readonly editingDeviceId = signal<string | null>(null);
  readonly isLoading = signal(false);
  readonly isSubmitting = signal(false);
  readonly isGeneratingDescription = signal(false);
  readonly errorMessage = signal('');
  readonly successMessage = signal('');
  readonly duplicateMessage = signal('');

  readonly selectedDevice = computed(
    () => this.devices().find((device) => device.id === this.selectedDeviceId()) ?? null,
  );

  readonly userNameMap = computed(() => {
    const map = new Map<string, string>();

    for (const user of this.users()) {
      if (user.id) {
        map.set(user.id, user.name);
      }
    }

    return map;
  });

  readonly deviceForm = this.formBuilder.nonNullable.group({
    name: ['', Validators.required],
    manufacturer: ['', Validators.required],
    type: ['Phone', Validators.required],
    operatingSystem: ['', Validators.required],
    osVersion: ['', Validators.required],
    processor: ['', Validators.required],
    ramAmountMB: [1, [Validators.required, Validators.min(1)]],
    description: ['', Validators.required],
  });

  readonly loginForm = this.formBuilder.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });

  readonly registerForm = this.formBuilder.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });

  constructor() {
    const token = localStorage.getItem('dm_token');
    const userId = localStorage.getItem('dm_user_id');
    const email = localStorage.getItem('dm_email');

    if (token && userId && email) {
      this.isAuthenticated.set(true);
      this.currentUserId.set(userId);
      this.currentUserEmail.set(email);
      this.screen.set('dashboard');
      this.loadData();
    }
  }

  openLogin(): void {
    this.screen.set('login');
    this.errorMessage.set('');
    this.successMessage.set('');
  }

  openRegister(): void {
    this.screen.set('register');
    this.errorMessage.set('');
    this.successMessage.set('');
  }

  register(): void {
    this.registerForm.markAllAsTouched();
    this.errorMessage.set('');
    this.successMessage.set('');

    if (this.registerForm.invalid) {
      this.errorMessage.set('Email and password are required for registration.');
      return;
    }

    this.authSubmitting.set(true);

    const payload = this.registerForm.getRawValue();
    this.api
      .register({
        email: payload.email.trim(),
        password: payload.password,
      })
      .pipe(finalize(() => this.authSubmitting.set(false)))
      .subscribe({
        next: (response) => {
          this.applyAuth(response);
          this.successMessage.set('Registration successful. You are now logged in.');
          this.screen.set('dashboard');
          this.loadData();
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage.set(
            this.getApiErrorMessage(error) ?? 'Registration failed. This email may already exist.',
          );
        },
      });
  }

  login(): void {
    this.loginForm.markAllAsTouched();
    this.errorMessage.set('');
    this.successMessage.set('');

    if (this.loginForm.invalid) {
      this.errorMessage.set('Email and password are required for login.');
      return;
    }

    this.authSubmitting.set(true);

    const payload = this.loginForm.getRawValue();
    this.api
      .login({
        email: payload.email.trim(),
        password: payload.password,
      })
      .pipe(finalize(() => this.authSubmitting.set(false)))
      .subscribe({
        next: (response) => {
          this.applyAuth(response);
          this.successMessage.set('Login successful.');
          this.screen.set('dashboard');
          this.loadData();
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage.set(this.getApiErrorMessage(error) ?? 'Invalid email or password.');
        },
      });
  }

  logout(): void {
    localStorage.removeItem('dm_token');
    localStorage.removeItem('dm_user_id');
    localStorage.removeItem('dm_email');
    this.isAuthenticated.set(false);
    this.currentUserId.set(null);
    this.currentUserEmail.set(null);
    this.allDevices.set([]);
    this.devices.set([]);
    this.users.set([]);
    this.selectedDeviceId.set(null);
    this.searchQuery.set('');
    this.formMode.set('create');
    this.editingDeviceId.set(null);
    this.resetFormState();
    this.openLogin();
  }

  loadData(): void {
    if (!this.isAuthenticated()) {
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    forkJoin({
      devices: this.api.getDevices(),
      users: this.api.getUsers(),
    })
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: ({ devices, users }) => {
          this.allDevices.set(devices);
          this.users.set(users);

          if (!this.searchQuery().trim()) {
            this.devices.set(devices);
            this.syncSelection(this.devices());
            return;
          }

          this.searchDevices(this.searchQuery().trim());
        },
        error: () => {
          this.errorMessage.set('Unable to load devices and users.');
        },
      });
  }

  onSearchInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const query = input.value;
    this.searchQuery.set(query);

    const trimmed = query.trim();
    if (!trimmed) {
      this.devices.set(this.allDevices());
      this.syncSelection(this.devices());
      return;
    }

    this.searchDevices(trimmed);
  }

  clearSearch(): void {
    this.searchQuery.set('');
    this.devices.set(this.allDevices());
    this.syncSelection(this.devices());
  }

  private searchDevices(query: string): void {
    this.isSearchLoading.set(true);

    this.api
      .searchDevices(query)
      .pipe(finalize(() => this.isSearchLoading.set(false)))
      .subscribe({
        next: (devices) => {
          this.devices.set(devices);
          this.syncSelection(devices);
        },
        error: () => {
          this.errorMessage.set('Unable to search devices right now.');
        },
      });
  }

  private syncSelection(deviceList: Device[]): void {
    if (!deviceList.length) {
      this.selectedDeviceId.set(null);
      return;
    }

    const currentSelectionStillExists = deviceList.some(
      (device) => device.id === this.selectedDeviceId(),
    );

    if (!currentSelectionStillExists) {
      this.selectedDeviceId.set(deviceList[0].id ?? null);
    }
  }

  selectDevice(deviceId: string | null): void {
    this.selectedDeviceId.set(deviceId);
  }

  prepareCreate(): void {
    this.formMode.set('create');
    this.editingDeviceId.set(null);
    this.resetFormState();
  }

  prepareEdit(device: Device): void {
    this.formMode.set('edit');
    this.editingDeviceId.set(device.id ?? null);
    this.duplicateMessage.set('');
    this.successMessage.set('');
    this.errorMessage.set('');

    this.deviceForm.setValue({
      name: device.name,
      manufacturer: device.manufacturer,
      type: device.type,
      operatingSystem: device.operatingSystem,
      osVersion: device.osVersion,
      processor: device.processor,
      ramAmountMB: device.ramAmountMB,
      description: device.description ?? '',
    });

    this.selectedDeviceId.set(device.id ?? null);
    this.deviceForm.markAsUntouched();
  }

  editDevice(device: Device, event: Event): void {
    event.stopPropagation();
    this.prepareEdit(device);
  }

  submitForm(): void {
    this.deviceForm.markAllAsTouched();
    this.duplicateMessage.set('');
    this.successMessage.set('');
    this.errorMessage.set('');

    if (this.deviceForm.invalid) {
      return;
    }

    const payload = this.buildPayload();

    if (this.formMode() === 'create' && this.isDuplicate(payload)) {
      this.duplicateMessage.set('A device with the same core details already exists.');
      return;
    }

    this.isSubmitting.set(true);

    const request =
      this.formMode() === 'create'
        ? this.api.createDevice(payload)
        : this.api.updateDevice(this.editingDeviceId()!, payload);

    request.pipe(finalize(() => this.isSubmitting.set(false))).subscribe({
      next: (createdDevice) => {
        this.successMessage.set(
          this.formMode() === 'create'
            ? 'Device created successfully.'
            : 'Device updated successfully.',
        );

        if (createdDevice && createdDevice.id) {
          this.selectedDeviceId.set(createdDevice.id);
        }

        this.formMode.set('create');
        this.editingDeviceId.set(null);
        this.resetFormState();
        this.loadData();
      },
      error: (error) => {
        if (error.status === 400) {
          this.errorMessage.set('Validation failed. Check all required fields and try again.');
          return;
        }

        this.errorMessage.set('The request could not be completed.');
      },
    });
  }

  deleteDevice(device: Device, event: Event): void {
    event.stopPropagation();

    if (!device.id || !window.confirm(`Delete ${device.name}?`)) {
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.api
      .deleteDevice(device.id)
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => {
          if (this.selectedDeviceId() === device.id) {
            this.selectedDeviceId.set(null);
          }

          if (this.editingDeviceId() === device.id) {
            this.prepareCreate();
          }

          this.successMessage.set('Device deleted successfully.');
          this.loadData();
        },
        error: () => {
          this.errorMessage.set('Unable to delete the selected device.');
        },
      });
  }

  assignToMe(device: Device, event: Event): void {
    event.stopPropagation();

    if (!device.id) {
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.api
      .assignToMe(device.id)
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => {
          this.successMessage.set('Device assigned to your account.');
          this.loadData();
        },
        error: () => {
          this.errorMessage.set('Unable to assign device.');
        },
      });
  }

  unassignFromMe(device: Device, event: Event): void {
    event.stopPropagation();

    if (!device.id) {
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.api
      .unassignFromMe(device.id)
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => {
          this.successMessage.set('Device unassigned from your account.');
          this.loadData();
        },
        error: () => {
          this.errorMessage.set('Unable to unassign device.');
        },
      });
  }

  resetFormState(): void {
    this.deviceForm.reset({
      name: '',
      manufacturer: '',
      type: 'Phone',
      operatingSystem: '',
      osVersion: '',
      processor: '',
      ramAmountMB: 1,
      description: '',
    });
    this.deviceForm.markAsPristine();
    this.deviceForm.markAsUntouched();
    this.duplicateMessage.set('');
  }

  generateDescription(): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    const rawValue = this.deviceForm.getRawValue();

    const requiredFields: Array<keyof GenerateDeviceDescriptionPayload> = [
      'name',
      'manufacturer',
      'type',
      'operatingSystem',
      'osVersion',
      'processor',
      'ramAmountMB',
    ];

    for (const field of requiredFields) {
      this.deviceForm.controls[field].markAsTouched();
    }

    if (
      !rawValue.name.trim() ||
      !rawValue.manufacturer.trim() ||
      !rawValue.type.trim() ||
      !rawValue.operatingSystem.trim() ||
      !rawValue.osVersion.trim() ||
      !rawValue.processor.trim() ||
      rawValue.ramAmountMB <= 0
    ) {
      this.errorMessage.set(
        'Complete the technical fields first (name, manufacturer, type, OS, version, processor, RAM).',
      );
      return;
    }

    const payload: GenerateDeviceDescriptionPayload = {
      name: rawValue.name.trim(),
      manufacturer: rawValue.manufacturer.trim(),
      type: rawValue.type.trim(),
      operatingSystem: rawValue.operatingSystem.trim(),
      osVersion: rawValue.osVersion.trim(),
      processor: rawValue.processor.trim(),
      ramAmountMB: rawValue.ramAmountMB,
    };

    this.isGeneratingDescription.set(true);

    this.api
      .generateDeviceDescription(payload)
      .pipe(finalize(() => this.isGeneratingDescription.set(false)))
      .subscribe({
        next: ({ description }) => {
          this.deviceForm.controls.description.setValue(description);
          this.deviceForm.controls.description.markAsDirty();
          this.deviceForm.controls.description.markAsTouched();
          this.successMessage.set('Description generated with AI.');
        },
        error: () => {
          this.errorMessage.set('Could not generate description right now.');
        },
      });
  }

  assignedUserLabel(device: Device): string {
    if (!device.userId) {
      return 'Available';
    }

    if (device.userId === this.currentUserId()) {
      return 'You';
    }

    return this.userNameMap().get(device.userId) ?? 'Assigned';
  }

  canAssignToMe(device: Device): boolean {
    return !device.userId;
  }

  canUnassignFromMe(device: Device): boolean {
    return !!device.userId && device.userId === this.currentUserId();
  }

  showAuthFieldError(form: 'login' | 'register', fieldName: 'email' | 'password'): boolean {
    const control =
      form === 'login' ? this.loginForm.controls[fieldName] : this.registerForm.controls[fieldName];
    return control.invalid && (control.touched || control.dirty);
  }

  showFieldError(fieldName: keyof DevicePayload): boolean {
    const control = this.deviceForm.controls[fieldName];
    return control.invalid && (control.touched || control.dirty);
  }

  private buildPayload(): DevicePayload {
    const rawValue = this.deviceForm.getRawValue();

    return {
      name: rawValue.name.trim(),
      manufacturer: rawValue.manufacturer.trim(),
      type: rawValue.type,
      operatingSystem: rawValue.operatingSystem.trim(),
      osVersion: rawValue.osVersion.trim(),
      processor: rawValue.processor.trim(),
      ramAmountMB: rawValue.ramAmountMB,
      description: rawValue.description.trim(),
    };
  }

  private isDuplicate(payload: DevicePayload): boolean {
    const candidateKey = this.toDuplicateKey(payload);
    return this.allDevices().some(
      (device) =>
        this.toDuplicateKey({
          name: device.name,
          manufacturer: device.manufacturer,
          type: device.type,
          operatingSystem: device.operatingSystem,
          osVersion: device.osVersion,
          processor: device.processor,
          ramAmountMB: device.ramAmountMB,
          description: device.description ?? '',
        }) === candidateKey,
    );
  }

  private toDuplicateKey(device: DevicePayload): string {
    return [
      device.name,
      device.manufacturer,
      device.type,
      device.operatingSystem,
      device.osVersion,
      device.processor,
      String(device.ramAmountMB),
    ]
      .map((value) => value.trim().toLowerCase())
      .join('|');
  }

  private applyAuth(response: AuthResponse): void {
    localStorage.setItem('dm_token', response.token);
    localStorage.setItem('dm_user_id', response.userId);
    localStorage.setItem('dm_email', response.email);
    this.isAuthenticated.set(true);
    this.currentUserId.set(response.userId);
    this.currentUserEmail.set(response.email);
  }

  private getApiErrorMessage(error: HttpErrorResponse): string | null {
    const message = (error.error as { message?: unknown } | null)?.message;
    return typeof message === 'string' && message.trim().length > 0 ? message : null;
  }
}
