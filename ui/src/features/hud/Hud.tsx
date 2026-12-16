import { GaugeBar } from './GaugeBar';
import { useGauges } from './useGauges';
import './hud.css';

export function Hud() {
  const gauges = useGauges();

  return (
    <div className="hud">
      {gauges.map((gauge) => (
        <GaugeBar key={gauge.id} gauge={gauge} />
      ))}
    </div>
  );
}