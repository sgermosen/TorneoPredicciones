import { useEffect, useState } from './dom.js';
import { sportsbook } from './hub.js';

const oneDay = 86400000;
const listeners = new Map();

export function listenToEvents() {
    sportsbook.on('ScoreUpdated', publish);
}

export function publish(event) {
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

export function isClosed(event) {
    return event.status === 'Scheduled' && new Date(event.startsAt).getTime() <= Date.now();
}

export function useStart(event) {
    const [, refresh] = useState(0);

    useEffect(() => {
        const left = new Date(event.startsAt).getTime() - Date.now();
        if (event.status !== 'Scheduled' || left <= 0 || left > oneDay) {
            return undefined;
        }

        const timer = setTimeout(() => refresh(count => count + 1), left);
        return () => clearTimeout(timer);
    }, [event.startsAt, event.status]);
}

export function useLiveEvent(event) {
    const [current, setCurrent] = useState(event);
    useStart(current);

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
