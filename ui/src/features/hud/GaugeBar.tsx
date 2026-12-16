import type { GaugeDto } from '../../shared/nui/messages';
import { gaugeDisplay } from './hudConfig';

interface GaugeBarProps {
  gauge: GaugeDto;
}

export function GaugeBar({ gauge }: GaugeBarProps) {
  const { label, color } = gaugeDisplay(gauge.id);
  const range = gauge.max - gauge.min;
  const percent = range > 0 ? Math.min(100, Math.max(0, ((gauge.value - gauge.min) / range) * 100)) : 0;

  return (
    <div className={`gauge is-${gauge.status.toLowerCase()}`}>
      <span className="gauge-label">{label}</span>
      <div className="gauge-track">
        <div className="gauge-fill" style={{ width: `${percent}%`, backgroundColor: color }} />
      </div>
      <span className="gauge-value">{gauge.value.toFixed(1)}</span>
    </div>
  );
}