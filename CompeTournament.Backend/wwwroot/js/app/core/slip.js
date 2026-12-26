import { api } from './api.js';
import { createStore } from './store.js';
import { onEvent } from './events.js';
import { refreshWallets, session$ } from './session.js';

const empty = {
    legs: [],
    kind: 'Single',
    stake: 100,
    stakes: {},
    wallet: { kind: 'Personal', scopeId: 0 },
    folds: [],
    teaserPoints: 0,
    continueOnTie: false,
    oddsPolicy: 'Better',
    voucherId: null,
    isShared: false,
    copiedFrom: null
};

export const slip$ = createStore({ ...empty, open: false, quote: null, quotes: {}, quoting: false, placing: false, error: null, receipts: null });

let storageKey = null;
let timer = null;
let round = 0;
let watching = [];
const attempts = new Map();

export function startSlip() {
    storageKey = `copa.slip.${session$.get().user.id}`;
    try {
        const saved = JSON.parse(localStorage.getItem(storageKey) ?? 'null');
        if (saved) {
            slip$.set({ ...empty, ...saved });
        }
    } catch {
        localStorage.removeItem(storageKey);
    }

    let previous = signature(slip$.get());
    slip$.subscribe(state => {
        const next = signature(state);
        if (next !== previous) {
            previous = next;
            save(state);
            watch(state);
            requote();
        }
    });
    watch(slip$.get());
    requote();
}

function signature(state) {
    return JSON.stringify(Object.keys(empty).map(name => name === 'legs'
        ? state.legs.map(leg => [leg.selectionId, leg.isBanker, leg.onlyListedStarters])
        : state[name]));
}

function save(state) {
    const saved = Object.fromEntries(Object.keys(empty).map(name => [name, state[name]]));
    localStorage.setItem(storageKey, JSON.stringify(saved));
}

function watch(state) {
    watching.forEach(stop => stop());
    const events = [...new Set(state.legs.map(leg => leg.eventId))];
    watching = events.map(id => onEvent(id, requote));
}

export function isPicked(state, selectionId) {
    return state.legs.some(leg => leg.selectionId === selectionId);
}

export function toggle(event, market, selection) {
    slip$.set(state => {
        if (isPicked(state, selection.id)) {
            return keepKind(state, state.legs.filter(leg => leg.selectionId !== selection.id));
        }

        const leg = {
            selectionId: selection.id,
            marketId: market.id,
            eventId: event.id,
            eventName: event.name,
            sportCode: event.sportCode,
            startsAt: event.startsAt,
            marketName: market.name,
            selectionName: selection.name,
            line: selection.line,
            odds: selection.odds,
            isBanker: false,
            onlyListedStarters: false
        };
        const others = state.legs.filter(other => other.marketId !== market.id);
        return { ...keepKind(state, [...others, leg]), receipts: null, copiedFrom: null };
    });
}

function keepKind(state, legs) {
    const change = { legs };
    if (legs.length < 2) {
        change.kind = 'Single';
        change.folds = [];
    } else if (state.legs.length < 2 && legs.length === 2 && state.kind === 'Single') {
        change.kind = 'Combo';
    } else if (state.kind === 'System' && legs.length < 3) {
        change.kind = 'Combo';
        change.folds = [];
    }

    return change;
}

export function removeLeg(selectionId) {
    slip$.set(state => keepKind(state, state.legs.filter(leg => leg.selectionId !== selectionId)));
}

export function changeLeg(selectionId, change) {
    slip$.set(state => ({ legs: state.legs.map(leg => leg.selectionId === selectionId ? { ...leg, ...change } : leg) }));
}

export function clearSlip() {
    slip$.set(state => ({ ...empty, stake: state.stake, wallet: state.wallet, oddsPolicy: state.oddsPolicy, quote: null, quotes: {}, error: null, receipts: null }));
}

export function loadSlip(request, legs) {
    slip$.set({
        ...empty,
        kind: request.kind,
        folds: request.folds ?? [],
        teaserPoints: request.teaserPoints ?? 0,
        continueOnTie: request.continueOnTie,
        copiedFrom: request.copiedFrom,
        stake: slip$.get().stake,
        legs,
        receipts: null,
        error: null,
        open: true
    });
}

export function toRequest(state, legs = state.legs, stake = state.stake) {
    return {
        kind: legs.length === 1 ? 'Single' : state.kind,
        wallet: state.wallet.kind,
        scopeId: state.wallet.scopeId,
        stake: stake || 0,
        folds: state.kind === 'System' ? state.folds : [],
        teaserPoints: state.kind === 'Teaser' ? state.teaserPoints : 0,
        continueOnTie: state.continueOnTie,
        oddsPolicy: state.oddsPolicy,
        voucherId: state.voucherId,
        isShared: state.isShared,
        copiedFrom: state.copiedFrom,
        legs: legs.map(leg => ({
            selectionId: leg.selectionId,
            odds: leg.odds,
            isBanker: leg.isBanker,
            onlyListedStarters: leg.onlyListedStarters
        }))
    };
}

export function isSeveralSingles(state) {
    return state.kind === 'Single' && state.legs.length > 1;
}

function requote() {
    clearTimeout(timer);
    timer = setTimeout(quote, 220);
}

async function quote() {
    const state = slip$.get();
    if (state.legs.length === 0) {
        slip$.set({ quote: null, quotes: {}, quoting: false, error: null });
        return;
    }

    const current = ++round;
    slip$.set({ quoting: true });
    try {
        if (isSeveralSingles(state)) {
            const answers = await Promise.all(state.legs.map(leg => api.post('bets/quote', toRequest(state, [leg], state.stakes[leg.selectionId] ?? state.stake))));
            if (current === round) {
                slip$.set({ quoting: false, error: null, quote: null, quotes: Object.fromEntries(answers.map((answer, index) => [state.legs[index].selectionId, answer])) });
            }
        } else {
            const answer = await api.post('bets/quote', toRequest(state));
            if (current === round) {
                slip$.set({ quoting: false, error: null, quote: answer, quotes: {} });
            }
        }
    } catch (error) {
        if (current === round) {
            slip$.set({ quoting: false, error: error.message });
        }
    }
}

export function acceptOdds() {
    slip$.set(state => {
        const quoted = new Map([state.quote, ...Object.values(state.quotes)]
            .filter(Boolean)
            .flatMap(answer => answer.legs)
            .map(leg => [leg.selectionId, leg.odds]));
        return { legs: state.legs.map(leg => ({ ...leg, odds: quoted.get(leg.selectionId) ?? leg.odds })) };
    });
    requote();
}

function findAttempt(request) {
    const content = JSON.stringify({ ...request, legs: request.legs.map(leg => ({ ...leg, odds: null })) });
    if (!attempts.has(content)) {
        attempts.set(content, crypto.randomUUID());
    }

    return content;
}

export async function place() {
    const state = slip$.get();
    if (state.placing || state.legs.length === 0) {
        return;
    }

    slip$.set({ placing: true, error: null });
    const tickets = isSeveralSingles(state)
        ? state.legs.map(leg => ({ legs: [leg], stake: state.stakes[leg.selectionId] ?? state.stake }))
        : [{ legs: state.legs, stake: state.stake }];
    const receipts = [];
    const pending = [];
    let problem = null;

    for (const ticket of tickets) {
        const request = toRequest(state, ticket.legs, ticket.stake);
        const attempt = findAttempt(request);
        try {
            receipts.push(await api.post('bets', { ...request, requestId: attempts.get(attempt) }));
            attempts.delete(attempt);
        } catch (error) {
            if (error.status >= 400 && error.status < 500) {
                attempts.delete(attempt);
            }

            problem = error.message;
            pending.push(...ticket.legs);
        }
    }

    slip$.set({
        placing: false,
        error: problem,
        receipts: receipts.length > 0 ? receipts : null,
        legs: pending,
        voucherId: null,
        kind: pending.length < 2 ? 'Single' : state.kind
    });
    if (receipts.length > 0) {
        refreshWallets();
    }

    requote();
}
