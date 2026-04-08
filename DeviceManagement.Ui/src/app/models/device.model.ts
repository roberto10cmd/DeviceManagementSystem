export interface Device {
  id?: string;
  name: string;
  manufacturer: string;
  type: string;
  operatingSystem: string;
  osVersion: string;
  processor: string;
  ramAmountMB: number;
  description?: string;
  userId?: string;
}

export type DevicePayload = Omit<Device, 'id' | 'userId'> & {
  description: string;
};
