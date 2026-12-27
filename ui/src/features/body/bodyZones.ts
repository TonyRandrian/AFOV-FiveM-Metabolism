import type { GaugeStatus } from '../../shared/nui/messages';

// Gauge id of each body zone (config/body-zones.json), from top to bottom.
export const BODY_ZONES = ['Head', 'Torso', 'LeftArm', 'RightArm', 'LeftLeg', 'RightLeg'] as const;

export type BodyZoneId = (typeof BODY_ZONES)[number];

export const BODY_ZONE_LABELS: Record<BodyZoneId, string> = {
    Head: 'Tête',
    Torso: 'Torse',
    LeftArm: 'Bras gauche',
    RightArm: 'Bras droit',
    LeftLeg: 'Jambe gauche',
    RightLeg: 'Jambe droite',
};

export const ZONE_STATUS_LABELS: Record<GaugeStatus, string> = {
    Healthy: 'Sain',
    Low: 'Blessé',
    Critical: 'Critique',
    Depleted: "Hors d'usage",
};