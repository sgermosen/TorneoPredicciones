import { createStore, useStore } from './store.js';

const locale = 'es-DO';
const integer = new Intl.NumberFormat(locale, { maximumFractionDigits: 0 });
const percent = new Intl.NumberFormat(locale, { style: 'percent', maximumFractionDigits: 0 });
const percentFine = new Intl.NumberFormat(locale, { style: 'percent', maximumFractionDigits: 1 });
const signed = new Intl.NumberFormat(locale, { maximumFractionDigits: 0, signDisplay: 'exceptZero' });

export const preferences = createStore({ odds: 'American', timeZone: undefined, criollo: false });

export function useOdds() {
    const format = useStore(preferences, state => state.odds);
    return odds => formatOdds(odds, format);
}

export function number(value) {
    return integer.format(value ?? 0);
}

export function difference(value) {
    return signed.format(value ?? 0).replace('-', '−');
}

export function share(value) {
    const size = Math.abs(value ?? 0);
    return (size > 0 && size < 0.1 ? percentFine : percent).format(value ?? 0);
}

export function count(value, one, many) {
    return `${number(value)} ${value === 1 ? one : many}`;
}

export function formatOdds(odds, format = 'American') {
    if (!odds || odds <= 1) {
        return '—';
    }

    if (format === 'Decimal') {
        return odds < 10 ? odds.toFixed(2) : odds.toFixed(1);
    }

    if (format === 'Fractional') {
        const [numerator, denominator] = toFraction(odds);
        return `${numerator}/${denominator}`;
    }

    const profit = odds - 1;
    const american = Math.round(odds >= 2 ? profit * 100 : 100 / profit);
    return `${odds >= 2 ? '+' : '−'}${american}`;
}

function toFraction(odds) {
    const profit = odds - 1;
    let best = [1, 1];
    let bestError = Infinity;

    for (let denominator = 1; denominator <= 20; denominator++) {
        const numerator = Math.round(profit * denominator);
        if (numerator === 0) {
            continue;
        }

        const error = Math.abs(numerator / denominator - profit) / profit;
        if (error < bestError) {
            best = [numerator, denominator];
            bestError = error;
        }

        if (bestError <= 0.004) {
            break;
        }
    }

    return best;
}

export function formatLine(line, withSign) {
    if (line === null || line === undefined) {
        return '';
    }

    const size = Math.abs(line);
    const fraction = { 0.25: '¼', 0.5: '½', 0.75: '¾' }[size % 1];
    const text = fraction ? `${Math.floor(size) || ''}${fraction}` : String(size);
    if (!withSign) {
        return text;
    }

    return line === 0 ? '0' : `${line > 0 ? '+' : '−'}${text}`;
}

function parts(date, options) {
    return new Intl.DateTimeFormat(locale, { timeZone: preferences.get().timeZone, ...options }).format(date);
}

function dayKey(date) {
    return new Intl.DateTimeFormat('en-CA', { timeZone: preferences.get().timeZone }).format(date);
}

export function today() {
    return dayKey(new Date());
}

export function moveDay(key, days) {
    const date = new Date(`${key}T12:00:00Z`);
    date.setUTCDate(date.getUTCDate() + days);
    return date.toISOString().slice(0, 10);
}

export function dayRange(key) {
    return { from: startOfDay(key), to: startOfDay(moveDay(key, 1)) };
}

function startOfDay(key) {
    const midnight = new Date(`${key}T00:00:00Z`).getTime();
    const shown = new Intl.DateTimeFormat('sv-SE', { timeZone: preferences.get().timeZone, dateStyle: 'short', timeStyle: 'medium' }).format(midnight);
    return new Date(2 * midnight - new Date(`${shown.replace(' ', 'T')}Z`).getTime()).toISOString();
}

export function time(value) {
    return parts(new Date(value), { hour: 'numeric', minute: '2-digit' });
}

export function day(value) {
    const date = new Date(value);
    const key = dayKey(date);
    const today = new Date();
    if (key === dayKey(today)) {
        return 'Hoy';
    }

    if (key === dayKey(new Date(today.getTime() + 86400000))) {
        return 'Mañana';
    }

    if (key === dayKey(new Date(today.getTime() - 86400000))) {
        return 'Ayer';
    }

    const text = parts(date, { weekday: 'short', day: 'numeric', month: 'short' });
    return text.charAt(0).toUpperCase() + text.slice(1);
}

export function moment(value) {
    return `${day(value)}, ${time(value)}`;
}

export function fullDate(value) {
    return parts(new Date(value), { day: 'numeric', month: 'long', year: 'numeric' });
}

export function ago(value) {
    const seconds = Math.round((Date.now() - new Date(value).getTime()) / 1000);
    if (seconds < 60) {
        return 'Ahora';
    }

    if (seconds < 3600) {
        return `Hace ${Math.floor(seconds / 60)} min`;
    }

    if (seconds < 86400) {
        return `Hace ${Math.floor(seconds / 3600)} h`;
    }

    return moment(value);
}

export function until(value, now = Date.now()) {
    const seconds = Math.max(0, Math.round((new Date(value).getTime() - now) / 1000));
    const minutes = Math.floor(seconds / 60);
    if (seconds < 3600) {
        return `${minutes}:${String(seconds % 60).padStart(2, '0')}`;
    }

    if (seconds < 86400) {
        return `${Math.floor(minutes / 60)} h ${minutes % 60} min`;
    }

    return `${Math.floor(seconds / 86400)} d ${Math.floor(minutes / 60) % 24} h`;
}
