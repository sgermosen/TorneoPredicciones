import { createStore } from './store.js';

const { HubConnectionBuilder, HubConnectionState, LogLevel } = window.signalR;

export const connection$ = createStore({ online: false, started: false });

function createHub(url, onStatus) {
    const hub = new HubConnectionBuilder()
        .withUrl(url)
        .withAutomaticReconnect({ nextRetryDelayInMilliseconds: context => Math.min(30000, 1000 * 2 ** context.previousRetryCount) })
        .configureLogging(LogLevel.None)
        .build();
    const rooms = new Map();
    let starting = null;

    hub.onreconnecting(() => onStatus?.(false));
    hub.onclose(() => onStatus?.(false));
    hub.onreconnected(() => {
        onStatus?.(true);
        rooms.forEach(room => hub.invoke(room.join, room.id).catch(() => { }));
    });

    async function start() {
        if (hub.state !== HubConnectionState.Disconnected) {
            return starting;
        }

        starting = hub.start().then(() => onStatus?.(true));
        try {
            await starting;
        } catch {
            onStatus?.(false);
            starting = new Promise(resolve => setTimeout(resolve, 5000)).then(start);
            await starting;
        }
    }

    return {
        start,
        on(event, handler) {
            hub.on(event, handler);
            return () => hub.off(event, handler);
        },
        enter(join, leave, id) {
            const key = `${join}:${id}`;
            const room = rooms.get(key) ?? { join, leave, id, visitors: 0 };
            room.visitors++;
            rooms.set(key, room);
            if (room.visitors === 1) {
                start().then(() => hub.invoke(join, id)).catch(() => { });
            }

            return () => {
                room.visitors--;
                if (room.visitors === 0) {
                    rooms.delete(key);
                    if (hub.state === HubConnectionState.Connected) {
                        hub.invoke(leave, id).catch(() => { });
                    }
                }
            };
        }
    };
}

export const sportsbook = createHub('/hubs/sportsbook', online => connection$.set({ online, started: true }));
export const tournament = createHub('/hubs/tournament');
