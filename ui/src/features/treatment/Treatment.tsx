import { useState } from 'react';
import type { ConsumableDto } from '../../shared/nui/messages';
import { useNuiMessage } from '../../shared/nui/useNuiMessage';
import { useGauges } from '../hud/useGauges';
import { TreatmentMenu } from './TreatmentMenu';

export function Treatment() {
    const gauges = useGauges();
    const [consumables, setConsumables] = useState<ConsumableDto[]>([]);
    const [isOpen, setIsOpen] = useState(false);

    useNuiMessage('consumablesUpdated', setConsumables);
    useNuiMessage('treatmentMenuToggled', setIsOpen);

    return isOpen && <TreatmentMenu gauges={gauges} consumables={consumables} />;
}