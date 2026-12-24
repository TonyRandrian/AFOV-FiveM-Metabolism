// Display name of each consumable (key = id in config/consumables.json).
const LABELS: Record<string, string> = {
    Bandage: 'Bandage',
    Medkit: 'Trousse de soin',
};

export function consumableLabel(id: string): string {
    return LABELS[id] ?? id;
}