import { useCallback, useState } from 'react';
import type { GaugeDto } from '../../shared/nui/messages';
import { useNuiMessage } from '../../shared/nui/useNuiMessage';

// The server only sends the gauges that changed: merge them into the ones we already have.
export function mergeGauges(current: GaugeDto[], updates: GaugeDto[]): GaugeDto[] {
  const merged = [...current];

  for (const update of updates) {
    const index = merged.findIndex((gauge) => gauge.id === update.id);
    if (index === -1) merged.push(update);
    else merged[index] = update;
  }

  return merged;
}

export function useGauges(): GaugeDto[] {
  const [gauges, setGauges] = useState<GaugeDto[]>([]);

  const onGaugesUpdated = useCallback((updates: GaugeDto[]) => {
    setGauges((current) => mergeGauges(current, updates));
  }, []);

  useNuiMessage('gaugesUpdated', onGaugesUpdated);
  return gauges;
}