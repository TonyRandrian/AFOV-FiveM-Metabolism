import type { GaugeDto } from '../../shared/nui/messages';
import { BodySilhouette } from '../body/BodySilhouette';
import { BODY_ZONE_LABELS, BODY_ZONES, ZONE_STATUS_LABELS } from '../body/bodyZones';
import { GaugeBar } from './GaugeBar';
import { gaugesShownIn } from './hudConfig';

interface HealthPanelProps {
    gauges: GaugeDto[];
}

export function HealthPanel({ gauges }: HealthPanelProps) {
    const health = gauges.find((gauge) => gauge.id === 'Health');

    return (
        <div className="health-panel">
            <h1>Santé</h1>
            <div className="health-panel-subtitle">
                <span>État du personnage</span>
                <span>{Math.round(health?.value ?? 0)} PV</span>
            </div>

            <div className="health-panel-body">
                <BodySilhouette gauges={gauges} />
                <ul className="health-panel-zones">
                    {BODY_ZONES.map((zone) => {
                        const zoneGauge = gauges.find((gauge) => gauge.id === zone);
                        const status = zoneGauge?.status ?? 'Healthy';

                        return (
                            <li key={zone}>
                                <span>{BODY_ZONE_LABELS[zone]}</span>
                                <span className={`zone-status is-${status.toLowerCase()}`}>
                                    {ZONE_STATUS_LABELS[status]} · {Math.round(zoneGauge?.value ?? 0)}%
                                </span>
                            </li>
                        );
                    })}
                </ul>
            </div>

            <div className="health-panel-needs">
                {gaugesShownIn('panel', gauges).map((gauge) => (
                    <GaugeBar key={gauge.id} gauge={gauge} detailed />
                ))}
            </div>
        </div>
    );
}