// Mirror of Afov.Metabolism.Contracts.Dtos.GaugeDto, as serialized by the server (GaugesPublisher).
export type GaugeStatus = 'Healthy' | 'Low' | 'Critical' | 'Depleted';

export interface GaugeDto {
  id: string;
  value: number;
  min: number;
  max: number;
  status: GaugeStatus;
}

// Every message sent by the client script (NuiBridge.Send), by type.
export interface NuiMessages {
  gaugesUpdated: GaugeDto[];
}

export type NuiMessageType = keyof NuiMessages;