export interface GaugeDisplay {
    label: string;
    color: string;
}

// Display of each gauge (key = gauge id in config/vitals.json). Colors from the v1 HUD.
const GAUGES: Record<string, GaugeDisplay> = {
    Health: { label: 'Santé', color: '#72cc72' },
    Apnea: { label: 'Oxygène', color: '#5db6e5' },
    Stamina: { label: 'Endurance', color: '#f0c850' },
    Hunger: { label: 'Faim', color: '#ea8e50' },
    Thirst: { label: 'Soif', color: '#59acf0' },
    Sleep: { label: 'Sommeil', color: '#ab7de2' },
    Hygiene: { label: 'Hygiène', color: '#5fc9b4' },
    Bladder: { label: 'Vessie', color: '#c28f54' },
    Temperature: { label: 'Température', color: '#e05050' },
    Head: { label: 'Tête', color: '#d98080' },
    Torso: { label: 'Torse', color: '#d98080' },
    LeftArm: { label: 'Bras gauche', color: '#d98080' },
    RightArm: { label: 'Bras droit', color: '#d98080' },
    LeftLeg: { label: 'Jambe gauche', color: '#d98080' },
    RightLeg: { label: 'Jambe droite', color: '#d98080' },
};

export function gaugeDisplay(id: string): GaugeDisplay {
    return GAUGES[id] ?? { label: id, color: '#dcdcdc' };
}