import type { GaugeDto, NuiMessages, NuiMessageType } from './messages';

// Outside of FiveM (npm run dev), simulates the client script with fake gauges.
function send<T extends NuiMessageType>(type: T, payload: NuiMessages[T]): void {
    window.postMessage({ type, payload }, '*');
}

const gauges: GaugeDto[] = [
    { id: 'Health', value: 100, min: 0, max: 100, status: 'Healthy' },
    { id: 'Apnea', value: 100, min: 0, max: 100, status: 'Healthy' },
    { id: 'Stamina', value: 70, min: 0, max: 100, status: 'Healthy' },
    { id: 'Hunger', value: 40, min: 0, max: 100, status: 'Healthy' },
    { id: 'Thirst', value: 18, min: 0, max: 100, status: 'Healthy' },
    { id: 'Sleep', value: 75, min: 0, max: 100, status: 'Healthy' },
    { id: 'Hygiene', value: 90, min: 0, max: 100, status: 'Healthy' },
    { id: 'Bladder', value: 60, min: 0, max: 100, status: 'Healthy' },
    { id: 'Temperature', value: 37, min: 34, max: 39, status: 'Healthy' },
    { id: 'Torso', value: 55, min: 0, max: 100, status: 'Low' },
    { id: 'LeftArm', value: 10, min: 0, max: 100, status: 'Critical' },
    { id: 'RightLeg', value: 0, min: 0, max: 100, status: 'Depleted' },
];

let started = false;

export function startDevMocks(): void {
    // StrictMode runs effects twice in development: start only once.
    if (started) return;
    started = true;

    send('gaugesUpdated', gauges);

    send('consumablesUpdated', [{ id: 'Bandage', quantity: 3 }, { id: 'Medkit', quantity: 0 }]);

    let isMenuOpen = false;
    let isPanelOpen = false;
    window.addEventListener('keydown', ({ key }) => {
        if (key === 'g') {
            isMenuOpen = !isMenuOpen;
            send('treatmentMenuToggled', isMenuOpen);
        } else if (key === 'k') {
            isPanelOpen = !isPanelOpen;
            send('healthPanelToggled', isPanelOpen);
        }
    });

    setInterval(() => {
        const thirst = gauges[2];
        thirst.value = thirst.value <= 0 ? 30 : thirst.value - 1;
        thirst.status = thirst.value <= 0 ? 'Depleted' : thirst.value <= 15 ? 'Critical' : 'Healthy';
        send('gaugesUpdated', [{ ...thirst }]);
    }, 500);
}