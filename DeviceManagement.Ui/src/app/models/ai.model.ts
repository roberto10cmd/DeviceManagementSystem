export interface GenerateDeviceDescriptionPayload {
  name: string;
  manufacturer: string;
  type: string;
  operatingSystem: string;
  osVersion: string;
  processor: string;
  ramAmountMB: number;
}

export interface GenerateDeviceDescriptionResponse {
  description: string;
}
