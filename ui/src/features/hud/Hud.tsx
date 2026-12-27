import { useState } from 'react';
import { useNuiMessage } from '../../shared/nui/useNuiMessage';
import { GaugeBar } from './GaugeBar';
import { HealthPanel } from './HealthPanel';
import { gaugesShownIn } from './hudConfig';
import { useGauges } from './useGauges';
import './hud.css';

export function Hud() {
    const gauges = useGauges();
    const [isVisible, setIsVisible] = useState(true);
    const [isPanelOpen, setIsPanelOpen] = useState(false);
    const [isTreatmentMenuOpen, setIsTreatmentMenuOpen] = useState(false);

    useNuiMessage('hudVisibilityChanged', setIsVisible);
    useNuiMessage('healthPanelToggled', setIsPanelOpen);
    useNuiMessage('treatmentMenuToggled', setIsTreatmentMenuOpen);

    if (!isVisible) return null;

    return (
        <>
            <div className="status-hud">
                {gaugesShownIn('status', gauges).map((gauge) => (
                    <GaugeBar key={gauge.id} gauge={gauge} />
                ))}
            </div>

            {isPanelOpen && !isTreatmentMenuOpen && <HealthPanel gauges={gauges} />}
        </>
    );
}