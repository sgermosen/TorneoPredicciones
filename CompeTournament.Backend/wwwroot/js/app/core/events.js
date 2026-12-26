import { useEffect, useState } from './dom.js';
import { sportsbook } from './hub.js';

const latest = new Map();
const listeners = new Map();

export function listenToEvents() {
    sportsbook.on('ScoreUpdated', publish);
}

export function publish(event) {
    latest.set(event.id, event);
    listeners.get(event.id)?.forEach(listener => listener(event));
    listeners.get('*')?.forEach(listener => listener(event));
}

export function onEvent(id, listener) {
    const group = listeners.get(id) ?? new Set();
    group.add(listener);
    listeners.set(id, group);
    return () => {
        group.delete(listener);
        if (group.size === 0) {
            listeners.delete(id);
        }
    };
}

export function useLiveEvent(event) {
    const [current, setCurrent] = useState(event);

    useEffect(() => {
        setCurrent(event);
        return onEvent(event.id, setCurrent);
    }, [event]);

    return current;
}

export function useLiveDetail(id, onChange) {
    useEffect(() => {
        const leave = sportsbook.enter('JoinEvent', 'LeaveEvent', Number(id));
        const stop = sportsbook.on('EventUpdated', event => {
            if (event.id === Number(id)) {
                onChange(event);
            }
        });

        return () => {
            stop();
            leave();
        };
    }, [id]);
}
