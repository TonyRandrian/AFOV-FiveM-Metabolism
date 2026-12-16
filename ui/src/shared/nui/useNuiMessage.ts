import { useEffect } from 'react';
import type { NuiMessages, NuiMessageType } from './messages';

// Calls `handler` each time the client script sends a message of this type (NuiBridge.Send).
export function useNuiMessage<T extends NuiMessageType>(type: T, handler: (payload: NuiMessages[T]) => void): void {
  useEffect(() => {
    const onMessage = (event: MessageEvent<{ type?: string; payload?: unknown }>) => {
      if (event.data?.type === type)
        handler(event.data.payload as NuiMessages[T]);
    };

    window.addEventListener('message', onMessage);
    return () => window.removeEventListener('message', onMessage);
  }, [type, handler]);
}