import { html, classes, useEffect, useMemo, useState } from '../core/dom.js';
import { api, useApi } from '../core/api.js';
import { isClosed, publish, useLiveDetail, useStart } from '../core/events.js';
import { count, formatLine, share, useOdds } from '../core/format.js';
import { Link, useTitle } from '../core/router.js';
import { slip$, toggle } from '../core/slip.js';
import { sides, sportIcon } from '../core/sports.js';
import { Countdown, Segmented, Tabs } from '../ui/controls.js';
import { Entrant, EventStatus } from '../ui/events.js';
import { Empty, Loader, Notice, toast } from '../ui/feedback.js';
import { Icon } from '../ui/icon.js';
import { OddsHistory } from '../ui/history.js';
import { LastRuns, MatchInsights, Trends, useInsights } from '../ui/insights.js';
import { OddsButton } from '../ui/odds.js';
import { Scoreboard } from '../ui/scoreboard.js';

const groups = [
    { value: 'main', label: 'Principales', test: market => market.isMain },
    { value: 'lines', label: 'Líneas', test: market => ['Handicap', 'Total', 'HomeTotal', 'AwayTotal'].includes(market.type) && market.period === 'FullTime' },
    { value: 'parts', label: 'Tramos', test: market => market.period !== 'FullTime' },
    { value: 'more', label: 'Más opciones', test: market => !market.isMain && market.period === 'FullTime' && !['Handicap', 'Total', 'HomeTotal', 'AwayTotal'].includes(market.type) }
];

export default function EventPage({ id }) {
    const request = useApi(`sportsbook/events/${id}`);
    useTitle(request.data?.name);
    useLiveDetail(id, event => {
        request.change(() => event);
        publish(event);
    });

    return html`
        <${Loader} request=${request} lines=${4} height=${150}>
            ${event => html`<${EventView} event=${event} />`}
        </${Loader}>`;
}

function EventView({ event }) {
    useStart(event);
    return html`
        ${event.format === 'Field' ? html`<${RacePage} event=${event} />` : html`<${MatchPage} event=${event} />`}
        <p class="page-end"><${Link} to=${`/app/reglas/${event.sportCode}`} class="link">Cuándo vale cada jugada<${Icon} name="chevron-right" size=${16} /></${Link}></p>`;
}

function Suspended({ event }) {
    return event.suspended && html`<${Notice} tone="warn" icon="lock">${event.suspendReason || 'Las jugadas están en pausa por ahora.'}</${Notice}>`;
}

function MatchPage({ event }) {
    const [group, setGroup] = useState('main');
    const [mode, setMode] = useState('normal');
    const options = groups
        .map(item => ({ ...item, count: event.markets.filter(item.test).length }))
        .filter(item => item.count > 0);
    const canBuild = event.status === 'Scheduled' && !isClosed(event) && !event.suspended && event.markets.length > 2;
    const markets = event.markets.filter(groups.find(item => item.value === group)?.test ?? (() => true));

    return html`
        <h1 class="sr-only">${event.name}</h1>
        <${Scoreboard} event=${event} />
        <${LineScore} event=${event} />
        <${Suspended} event=${event} />
        <${Segmented} label="Qué quieres ver" value=${mode} onChange=${setMode}
            options=${[
                { value: 'normal', label: 'Jugadas' },
                canBuild && { value: 'builder', label: 'Crear jugada', icon: 'sparkles' },
                { value: 'insights', label: 'Estadísticas', icon: 'chart-bar' }
            ].filter(Boolean)} />
        <h2 class="sr-only">${{ insights: 'Estadísticas', builder: 'Crear jugada' }[mode] ?? 'Jugadas'}</h2>
        ${mode === 'insights' && html`<${MatchInsights} event=${event} />`}
        ${mode === 'builder' && canBuild && html`<${Builder} event=${event} onDone=${() => setMode('normal')} />`}
        ${(mode === 'normal' || (mode === 'builder' && !canBuild)) && html`
                ${options.length > 1 && html`<${Tabs} label="Mercados" options=${options} value=${group} onChange=${setGroup} />`}
                ${markets.length === 0
                    ? html`<${Empty} icon="ticket" title="No hay jugadas abiertas">Este evento ya no acepta jugadas o todavía no tiene cuotas.</${Empty}>`
                    : html`<${Markets} event=${event} markets=${markets} />`}`}`;
}

function LineScore({ event }) {
    const parts = [
        event.firstHomeScore !== null && { title: '1ro', home: event.firstHomeScore, away: event.firstAwayScore },
        event.halfHomeScore !== null && { title: 'Mitad', home: event.halfHomeScore, away: event.halfAwayScore }
    ].filter(Boolean);
    if (parts.length === 0) {
        return null;
    }

    return html`
        <table class="line-score">
            <thead><tr><th scope="col" class="sr-only">Equipo</th>${parts.map(part => html`<th scope="col" key=${part.title}>${part.title}</th>`)}<th scope="col">Total</th></tr></thead>
            <tbody>
                ${sides(event).map(row => html`
                    <tr key=${row.side}>
                        <th scope="row">${row.team?.name}</th>
                        ${parts.map(part => html`<td key=${part.title}>${row.side === 'HOME' ? part.home : part.away}</td>`)}
                        <td><strong>${row.score ?? 0}</strong></td>
                    </tr>`)}
            </tbody>
        </table>`;
}

function Markets({ event, markets, onPick, picked }) {
    const blocks = useMemo(() => {
        const list = [];
        markets.forEach(market => {
            const isLine = ['Handicap', 'Total', 'HomeTotal', 'AwayTotal'].includes(market.type);
            const key = isLine ? `${market.type}:${market.period}` : String(market.id);
            const block = list.find(item => item.key === key);
            if (block) {
                block.markets.push(market);
            } else {
                list.push({ key, isLine, markets: [market] });
            }
        });
        return list;
    }, [markets]);

    return html`<div class="markets">${blocks.map(block => html`<${MarketBlock} key=${block.key} event=${event} block=${block} onPick=${onPick} picked=${picked} />`)}</div>`;
}

function MarketBlock({ event, block, onPick, picked }) {
    const [market] = block.markets;
    const [history, setHistory] = useState(false);
    const title = block.markets.length > 1 ? blockTitle(market) : market.name;
    const order = sides(event).map(row => row.side);
    const lines = [...block.markets].sort((a, b) => (a.line ?? 0) - (b.line ?? 0));

    return html`
        <section class="card market">
            <header class="market-header">
                <h3>${title}</h3>
                ${market.status !== 'Open' && html`<span class="tag is-draw"><${Icon} name="lock" size=${13} />${market.suspendReason || 'En pausa'}</span>`}
                ${!onPick && html`<button type="button" class="icon-button is-small" aria-expanded=${history ? 'true' : 'false'} aria-label=${`Movimiento de la cuota: ${title}`} onClick=${() => setHistory(!history)}><${Icon} name="chart-line" size=${18} /></button>`}
            </header>
            ${history && html`<${OddsHistory} market=${market} />`}
            ${block.isLine
                ? html`
                    <div class="line-grid">
                        ${lines.map(item => {
                            const cells = item.type === 'Handicap' ? order.map(code => item.selections.find(selection => selection.code === code)) : item.selections;
                            return cells.map(selection => selection && html`<${OddsButton} key=${selection.id} event=${event} market=${item} selection=${selection} layout="row" onPick=${onPick} picked=${picked?.(selection)} />`);
                        })}
                    </div>`
                : html`
                    <div class=${classes('option-grid', `of-${gridSize(market)}`)}>
                        ${market.selections.map(selection => html`<${OddsButton} key=${selection.id} event=${event} market=${market} selection=${selection} layout=${gridSize(market) > 3 ? 'stack' : 'row'} onPick=${onPick} picked=${picked?.(selection)} />`)}
                    </div>`}
        </section>`;
}

function gridSize(market) {
    if (market.type === 'CorrectScore') {
        return 4;
    }

    return market.selections.length === 3 ? 3 : 2;
}

function blockTitle(market) {
    const names = { Handicap: 'Hándicap', Total: 'Total', HomeTotal: 'Total del local', AwayTotal: 'Total del visitante' };
    return market.period === 'FullTime' ? names[market.type] ?? market.name : market.name;
}

function Builder({ event, onDone }) {
    const [ids, setIds] = useState([]);
    const [quote, setQuote] = useState(null);
    const [error, setError] = useState(null);
    const format = useOdds();
    const accepted = event.markets.filter(market => market.status === 'Open' && market.type !== 'CorrectScore');

    useEffect(() => {
        if (ids.length < 2) {
            setQuote(null);
            setError(null);
            return undefined;
        }

        let active = true;
        const timer = setTimeout(async () => {
            try {
                const answer = await api.post(`sportsbook/events/${event.id}/builder`, { selectionIds: ids });
                if (active) {
                    setQuote(answer);
                    setError(null);
                }
            } catch (failure) {
                if (active) {
                    setQuote(null);
                    setError(failure.message);
                }
            }
        }, 200);
        return () => {
            active = false;
            clearTimeout(timer);
        };
    }, [ids]);

    function pick(selection, market) {
        setIds(current => {
            if (current.includes(selection.id)) {
                return current.filter(id => id !== selection.id);
            }

            const siblings = market.selections.map(item => item.id);
            return [...current.filter(id => !siblings.includes(id)), selection.id].slice(-6);
        });
    }

    function add() {
        toggle(event, { id: `builder-${event.id}`, name: 'Jugada creada' }, { id: quote.selectionId, name: quote.name, odds: quote.odds, line: null });
        slip$.set({ open: true });
        toast('Tu jugada está en el boleto.', { tone: 'win' });
        onDone();
    }

    return html`
        <div class="builder">
            <p class="muted">Une de 2 a 6 jugadas de este partido. La cuota tiene en cuenta que unas dependen de otras, por eso no es una simple multiplicación.</p>
            <${Markets} event=${event} markets=${accepted} onPick=${pick} picked=${selection => ids.includes(selection.id)} />
            <div class="builder-bar">
                <div>
                    <strong>${count(ids.length, 'jugada elegida', 'jugadas elegidas')}</strong>
                    ${error && html`<p class="loss">${error}</p>`}
                    ${quote && html`<p class="muted">Probabilidad estimada ${share(quote.winChance)}</p>`}
                </div>
                ${quote && html`<span class="builder-odds condensed">${format(quote.odds)}</span>`}
                <button type="button" class="button is-primary" disabled=${!quote} onClick=${add}>Agregar al boleto</button>
            </div>
        </div>`;
}

function RacePage({ event }) {
    const insights = useInsights(event.id).data;
    const winner = event.markets.find(market => market.type === 'RaceWinner');
    const places = event.markets.filter(market => market.type === 'TopFinish');
    const matchups = event.markets.filter(market => market.type === 'Matchup');
    const others = event.markets.filter(market => !['RaceWinner', 'TopFinish', 'Matchup'].includes(market.type));
    const finished = event.status === 'Finished';
    const conditions = [event.distance && `${event.distance} m`, event.surface, event.conditions].filter(Boolean);
    const isHorse = event.sportCode === 'horse_racing';
    const showsPosition = finished || event.entrants.some(entrant => entrant.gate);

    function price(market, entrant) {
        const selection = market?.selections.find(item => item.entrantId === entrant.id);
        return selection ? html`<${OddsButton} event=${event} market=${market} selection=${selection} label="" layout="cell" />` : html`<span class="muted">—</span>`;
    }

    return html`
        <header class="race-header">
            <p class="match-header"><${Icon} name=${sportIcon(event.sportCode)} size=${18} /><span class="match-competition">${event.competition}</span>${event.isVirtual && html`<span class="tag is-info">Simulado</span>`}<${EventStatus} event=${event} /></p>
            <h1 class="page-title">${event.name}</h1>
            <p class="muted">${[event.venue, ...conditions].filter(Boolean).join(' · ')}</p>
            ${event.status === 'Scheduled' && html`<${Countdown} to=${event.startsAt} prefix="Cierra en " />`}
        </header>
        <${Suspended} event=${event} />
        <div class="table-scroll">
            <table class=${classes('race-card', finished && 'is-finished')}>
                <thead>
                    <tr>
                        ${showsPosition && html`<th scope="col">${finished ? 'Llegada' : 'Puesto'}</th>`}
                        <th scope="col">${isHorse ? 'Ejemplar' : 'Participante'}</th>
                        ${isHorse && html`<th scope="col" class="only-wide">Peso</th>`}
                        <th scope="col" class="is-price">Gana</th>
                        ${places.map(market => html`<th scope="col" class="is-price" key=${market.id}>${placeTitle(market)}</th>`)}
                    </tr>
                </thead>
                <tbody>
                    ${event.entrants.map(entrant => html`
                        <tr key=${entrant.id} class=${classes(entrant.status !== 'Active' && 'is-out')}>
                            ${showsPosition && html`<td class="race-position">${(finished ? entrant.position : entrant.gate) ?? '—'}</td>`}
                            <th scope="row">
                                <${Entrant} entrant=${entrant} plain=${!isHorse}>
                                    <${LastRuns} form=${insights?.runners.find(item => item.entrantId === entrant.id)} />
                                    ${(entrant.gate || entrant.equipment) && html`<small class=${classes(!entrant.equipment && 'only-small')}>${[entrant.equipment, entrant.gate && !finished && `${entrant.equipment ? 'sale' : 'Sale'} del puesto ${entrant.gate}`].filter(Boolean).join(' · ')}</small>`}
                                    ${entrant.status === 'Scratched' && html`<span class="tag is-loss">Retirado</span>`}
                                    ${entrant.status === 'DidNotFinish' && html`<span class="tag">No terminó</span>`}
                                    ${entrant.status === 'Disqualified' && html`<span class="tag is-loss">Descalificado</span>`}
                                    ${entrant.excluded && html`<span class="tag">Corre sin jugadas</span>`}
                                </${Entrant}>
                            </th>
                            ${isHorse && html`<td class="only-wide">${entrant.weight ? `${formatLine(entrant.weight)} lb` : '—'}</td>`}
                            <td class="is-price" data-label="Gana">${price(winner, entrant)}</td>
                            ${places.map(market => html`<td class="is-price" key=${market.id} data-label=${placeTitle(market)}>${price(market, entrant)}</td>`)}
                        </tr>`)}
                </tbody>
            </table>
        </div>
        ${insights && html`<${Trends} items=${insights.trends} />`}
        ${matchups.length > 0 && html`<h2 class="section-title">Cara a cara</h2><${Markets} event=${event} markets=${matchups} />`}
        ${others.length > 0 && html`<h2 class="section-title">Más opciones</h2><${Markets} event=${event} markets=${others} />`}`;
}

function placeTitle(market) {
    const places = /\d+/.exec(market.name)?.[0];
    return places ? `Top ${places}` : market.name;
}
