// Gauge id of each body zone (config/body-zones.json), from top to bottom.
export const BODY_ZONES = ['Head', 'Torso', 'LeftArm', 'RightArm', 'LeftLeg', 'RightLeg'] as const;

export type BodyZoneId = (typeof BODY_ZONES)[number];