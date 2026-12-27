import { useState, type CSSProperties } from 'react';
import { useNuiMessage } from '../../shared/nui/useNuiMessage';
import './sleep.css';

const OPEN_EYES = 90;
const CLOSED_EYES = 15;

export function SleepOverlay() {
    const [drowsiness, setDrowsiness] = useState(0);
    useNuiMessage('drowsinessUpdated', setDrowsiness);

    const style = {
        opacity: drowsiness > 0 ? 1 : 0,
        '--eye-opening': `${OPEN_EYES - drowsiness * (OPEN_EYES - CLOSED_EYES)}%`,
    } as CSSProperties;

    return <div className="sleep-overlay" style={style} />;
}