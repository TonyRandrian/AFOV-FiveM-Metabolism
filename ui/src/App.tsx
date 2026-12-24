import { useEffect } from 'react';
import { Hud } from './features/hud/Hud';
import { startDevMocks } from './shared/nui/devMocks';
import { isInGame, postToClient } from './shared/nui/nuiClient';
import { Treatment } from './features/treatment/Treatment';

export default function App() {
    useEffect(() => {
        if (isInGame) void postToClient('uiReady');
        else startDevMocks();
    }, []);

    return (
        <>
            <Hud />
            <Treatment />
        </>
    );
}