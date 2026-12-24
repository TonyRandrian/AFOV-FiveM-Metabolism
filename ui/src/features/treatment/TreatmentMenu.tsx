import { useEffect, useState } from 'react';
import type { ConsumableDto, GaugeDto } from '../../shared/nui/messages';
import { postToClient } from '../../shared/nui/nuiClient';
import { BodySilhouette } from '../body/BodySilhouette';
import { BODY_ZONES } from '../body/bodyZones';
import { gaugeDisplay } from '../hud/hudConfig';
import { consumableLabel } from './treatmentConfig';
import './treatment.css';

const ZONE_ROW = 0;
const CLOSE_KEYS = ['Escape', 'Backspace', 'g', 'G'];

interface TreatmentMenuProps {
    gauges: GaugeDto[];
    consumables: ConsumableDto[];
}

function playSound(name: string): void {
    void postToClient('playSound', { name });
}

export function TreatmentMenu({ gauges, consumables }: TreatmentMenuProps) {
    const [selectedRow, setSelectedRow] = useState(ZONE_ROW);
    const [zoneIndex, setZoneIndex] = useState(BODY_ZONES.indexOf('Torso'));

    const rowCount = consumables.length + 1;
    const zone = BODY_ZONES[zoneIndex];
    const zoneLabel = gaugeDisplay(zone).label;
    const zoneHealth = gauges.find((gauge) => gauge.id === zone)?.value ?? 0;

    function moveSelection(step: number) {
        setSelectedRow((selectedRow + step + rowCount) % rowCount);
        playSound('NAV_UP_DOWN');
    }

    function changeZone(step: number) {
        setZoneIndex((zoneIndex + step + BODY_ZONES.length) % BODY_ZONES.length);
        playSound('NAV_LEFT_RIGHT');
    }

    function consume({ id, quantity }: ConsumableDto) {
        if (quantity === 0) {
            playSound('ERROR');
            return;
        }

        playSound('SELECT');
        void postToClient('useConsumable', { consumableId: id, zoneId: zone });
    }

    useEffect(() => {
        function onKeyDown({ key, repeat }: KeyboardEvent) {
            if (repeat) return;

            if (CLOSE_KEYS.includes(key)) void postToClient('closeTreatmentMenu');
            else if (key === 'ArrowUp') moveSelection(-1);
            else if (key === 'ArrowDown') moveSelection(1);
            else if (key === 'ArrowLeft') changeZone(-1);
            else if (key === 'ArrowRight') changeZone(1);
            else if (key === 'Enter' && selectedRow !== ZONE_ROW) consume(consumables[selectedRow - 1]);
        }

        window.addEventListener('keydown', onKeyDown);
        return () => window.removeEventListener('keydown', onKeyDown);
    });

    return (
        <div className="treatment">
            <div className="treatment-menu">
                <h1>Soins</h1>

                <div
                    className={`treatment-row ${selectedRow === ZONE_ROW ? 'is-selected' : ''}`}
                    onMouseEnter={() => setSelectedRow(ZONE_ROW)}
                >
                    <span>Zone à soigner</span>
                    <span>
                        <span className="treatment-arrow" onClick={() => changeZone(-1)}>‹</span>
                        {zoneLabel}
                        <span className="treatment-arrow" onClick={() => changeZone(1)}>›</span>
                    </span>
                </div>

                {consumables.map((consumable, index) => (
                    <div
                        key={consumable.id}
                        className={`treatment-row ${selectedRow === index + 1 ? 'is-selected' : ''} ${consumable.quantity === 0 ? 'is-empty' : ''}`}
                        onMouseEnter={() => setSelectedRow(index + 1)}
                        onClick={() => consume(consumable)}
                    >
                        <span>{consumableLabel(consumable.id)}</span>
                        <span>x{consumable.quantity}</span>
                    </div>
                ))}

                <p>↑ ↓ naviguer · ← → zone · Entrée utiliser · Échap fermer</p>
            </div>

            <div className="treatment-body">
                <BodySilhouette gauges={gauges} target={zone} />
                <div className="treatment-caption">
                    <span>{zoneLabel}</span>
                    <span>{Math.round(zoneHealth)}%</span>
                </div>
            </div>
        </div>
    );
}