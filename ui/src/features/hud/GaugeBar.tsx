import type { CSSProperties } from 'react';
import type { GaugeDto } from '../../shared/nui/messages';
import { gaugeDisplay } from './hudConfig';

interface GaugeBarProps {
    gauge: GaugeDto;
    detailed?: boolean;
}

export function GaugeBar({ gauge, detailed = false }: GaugeBarProps) {
    const { label, color, icon: Icon, hideWhenFull, unit, lowAlertColor } = gaugeDisplay(gauge.id);
    const range = gauge.max - gauge.min;
    const percent = range > 0 ? Math.min(100, Math.max(0, ((gauge.value - gauge.min) / range) * 100)) : 0;

    const isAlert = gauge.status === 'Critical' || gauge.status === 'Depleted';
    const isTooLow = percent < 50;
    const isHidden = !detailed && hideWhenFull && percent >= 100;
    const classes = ['gauge', detailed ? 'is-detailed' : '', isAlert ? 'is-alert' : '', isHidden ? 'is-hidden' : ''].join(' ');

    return (
        <div className={classes} style={{ '--gauge-color': color, '--alert-color': isTooLow ? lowAlertColor : undefined } as CSSProperties}>
            <span className="gauge-icon">
                <Icon />
            </span>
            <div className="gauge-content">
                {detailed && (
                    <div className="gauge-label">
                        <span>{label}</span>
                        {!unit && <span>{Math.round(percent)}%</span>}
                    </div>
                )}
                {unit ? (
                    <span className="gauge-number">{gauge.value.toFixed(1)}{unit}</span>
                ) : (
                    <div className="gauge-track">
                        <div className="gauge-fill" style={{ width: `${percent}%` }} />
                    </div>
                )}
            </div>
        </div>
    );
}