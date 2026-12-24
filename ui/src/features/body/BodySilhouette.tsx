import type { ReactNode } from 'react';
import type { GaugeDto } from '../../shared/nui/messages';
import { BODY_ZONES, type BodyZoneId } from './bodyZones';
import './body.css';

// Front view: the character's right side is on the left of the drawing.
const SHAPES: Record<BodyZoneId, ReactNode> = {
    Head: <circle cx="100" cy="38" r="25" />,
    Torso: <path d="M89 66 L111 66 L113 76 Q138 79 143 92 L136 150 Q130 176 132 204 L68 204 Q70 176 64 150 L57 92 Q62 79 87 76 Z" />,
    RightArm: <rect x="31" y="88" width="22" height="128" rx="11" transform="rotate(9 42 88)" />,
    LeftArm: <rect x="147" y="88" width="22" height="128" rx="11" transform="rotate(-9 158 88)" />,
    RightLeg: <rect x="70" y="210" width="27" height="155" rx="12" transform="rotate(3 83 210)" />,
    LeftLeg: <rect x="103" y="210" width="27" height="155" rx="12" transform="rotate(-3 116 210)" />,
};

interface BodySilhouetteProps {
    gauges: GaugeDto[];
    target?: BodyZoneId;
}

export function BodySilhouette({ gauges, target }: BodySilhouetteProps) {
    return (
        <svg className="body-silhouette" viewBox="0 0 200 380">
            {BODY_ZONES.map((zone) => {
                const status = gauges.find((gauge) => gauge.id === zone)?.status ?? 'Healthy';

                return (
                    <g key={zone} className={`body-zone is-${status.toLowerCase()} ${zone === target ? 'is-target' : ''}`}>
                        {SHAPES[zone]}
                    </g>
                );
            })}
        </svg>
    );
}
