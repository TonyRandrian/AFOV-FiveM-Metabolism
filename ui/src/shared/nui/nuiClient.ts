declare global {
  interface Window {
    GetParentResourceName?: () => string;
  }
}

export const isInGame = typeof window.GetParentResourceName === 'function';

const resourceName = window.GetParentResourceName?.() ?? 'afov_metabolism';

// Calls a NUI callback registered by the client script (NuiBridge).
export async function postToClient(callback: string, body: unknown = {}): Promise<void> {
  if (!isInGame) return;

  await fetch(`https://${resourceName}/${callback}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json; charset=UTF-8' },
    body: JSON.stringify(body),
  });
}