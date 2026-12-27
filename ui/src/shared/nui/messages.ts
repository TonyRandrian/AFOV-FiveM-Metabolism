// Mirror of Afov.Metabolism.Contracts.Dtos.GaugeDto, as serialized by the server (GaugesPublisher).
export type GaugeStatus = 'Healthy' | 'Low' | 'Critical' | 'Depleted';

export interface GaugeDto {
    id: string;
    value: number;
    min: number;
    max: number;
    status: GaugeStatus;
}

// Mirror of Afov.Metabolism.Contracts.Dtos.ConsumableDto (ConsumablesPublisher).
export interface ConsumableDto {
    id: string;
    quantity: number;
}

// Every message sent by the client script (NuiBridge.Send), by type.
export interface NuiMessages {
    gaugesUpdated: GaugeDto[];
    consumablesUpdated: ConsumableDto[];
    treatmentMenuToggled: boolean;
    drowsinessUpdated: number;
    hudVisibilityChanged: boolean;
    healthPanelToggled: boolean;
}

export type NuiMessageType = keyof NuiMessages;