import { Droplet, Footprints, Heart, Moon, Package, Sparkles, Thermometer, Toilet, Utensils, Wind, Weight, type LucideIcon } from 'lucide-react';
import type { GaugeDto } from '../../shared/nui/messages';

// 'status': always visible next to the minimap. 'panel': in the health panel (K).
export type GaugePlace = 'status' | 'panel';

export interface GaugeDisplay {
    label: string;
    color: string;
    icon: LucideIcon;
    place: GaugePlace;
    hideWhenFull?: boolean;
    unit?: string;
    lowAlertColor?: string;
}

// Display of each gauge (key = gauge id in config/vitals.json). Body zones are in features/body.
const GAUGES: Record<string, GaugeDisplay> = {
    Health: { label: 'Santé', color: '114, 204, 114', icon: Heart, place: 'status' },
    Apnea: { label: 'Oxygène', color: '93, 182, 229', icon: Wind, place: 'status', hideWhenFull: true },
    Stamina: { label: 'Endurance', color: '240, 200, 80', icon: Footprints, place: 'status', hideWhenFull: true },
    Hunger: { label: 'Faim', color: '234, 142, 80', icon: Utensils, place: 'panel' },
    Thirst: { label: 'Soif', color: '89, 172, 240', icon: Droplet, place: 'panel' },
    Sleep: { label: 'Sommeil', color: '171, 125, 226', icon: Moon, place: 'panel' },
    Hygiene: { label: 'Hygiène', color: '95, 201, 180', icon: Sparkles, place: 'panel' },
    Bladder: { label: 'Vessie', color: '194, 143, 84', icon: Toilet, place: 'panel' },
    Temperature: { label: 'Température', color: '224, 80, 80', icon: Thermometer, place: 'panel', unit: '°C', lowAlertColor: '93, 182, 229' },
    Load: { label: 'Charge', color: '190, 190, 190', icon: Weight, place: 'panel', unit: ' kg' },
};

export function gaugeDisplay(id: string): GaugeDisplay {
    return GAUGES[id] ?? { label: id, color: '220, 220, 220', icon: Package, place: 'panel' };
}

export function gaugesShownIn(place: GaugePlace, gauges: GaugeDto[]): GaugeDto[] {
    return gauges.filter((gauge) => GAUGES[gauge.id]?.place === place);
}