import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';

import { App } from './app';
import { DeviceManagementApiService } from './services/device-management-api.service';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [
        {
          provide: DeviceManagementApiService,
          useValue: {
            getDevices: () => of([]),
            getUsers: () => of([]),
            createDevice: () => of(null),
            updateDevice: () => of(null),
            deleteDevice: () => of(undefined),
          },
        },
      ],
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('should render dashboard title', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('h1')?.textContent).toContain('Devices dashboard');
  });
});
