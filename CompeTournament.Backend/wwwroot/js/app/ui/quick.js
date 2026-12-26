import { html, useState } from '../core/dom.js';
import { api } from '../core/api.js';
import { boardCode, sides } from '../core/sports.js';
import { isPicked, slip$, toggle } from '../core/slip.js';
import { toast } from './feedback.js';
import { Icon } from './icon.js';

const pattern = /^(\d{3,9})\s*([HX+\-−]?)$/i;

export function QuickEntry({ events }) {
    const [text, setText] = useState('');
    const [error, setError] = useState(null);
    const hasDraw = events.some(event => event.mainMarkets.some(market => market.type === 'MatchResult'));

    async function add(submit) {
        submit.preventDefault();
        const [, code, suffix] = pattern.exec(text.trim()) ?? [];
        if (!code) {
            setError('Escribe el código que sale al lado del equipo.');
            return;
        }

        try {
            const id = Math.floor((Number(code) - 101) / 2);
            const event = events.find(item => item.id === id) ?? await api.get(`sportsbook/events/${id}`);
            const pick = find(event, Number(code), suffix.toUpperCase());
            if (!pick) {
                setError('Esa jugada no está abierta ahora.');
                return;
            }

            if (!isPicked(slip$.get(), pick.selection.id)) {
                toggle(event, pick.market, pick.selection);
            }

            toast(`${pick.selection.name} está en tu boleto.`, { tone: 'win' });
            setText('');
            setError(null);
        } catch (failure) {
            setError(failure.status === 404 ? 'No hay ningún equipo con ese código.' : failure.message);
        }
    }

    return html`
        <form class="quick-entry" onSubmit=${add}>
            <label for="codigo-rapido">Jugar por código</label>
            <div class="input-group">
                <input id="codigo-rapido" class="input condensed" autocomplete="off" placeholder="125H" value=${text} aria-describedby="codigo-ayuda"
                       aria-invalid=${error ? 'true' : undefined} onInput=${event => { setText(event.target.value); setError(null); }} />
                <button type="submit" class="button is-primary"><${Icon} name="plus" size=${18} />Agregar</button>
            </div>
            <p id="codigo-ayuda" class=${error ? 'field-hint loss' : 'field-hint'} role=${error ? 'alert' : undefined}>
                ${error ?? `Solo el código juega a ganar. Agrega H para el hándicap, ${hasDraw ? 'X para el empate, ' : ''}+ para más o − para menos.`}
            </p>
        </form>`;
}

function find(event, code, suffix) {
    const side = sides(event).map(row => row.side).find(value => boardCode(event, value) === code);
    const markets = event.mainMarkets ?? event.markets.filter(market => market.isMain);
    const types = { '': ['Winner', 'MatchResult'], H: ['Handicap'], X: ['MatchResult'] }[suffix] ?? ['Total'];
    const wanted = { '': side, H: side, X: 'DRAW', '+': 'OVER' }[suffix] ?? 'UNDER';
    const market = markets.find(item => types.includes(item.type) && item.status === 'Open' && item.period === 'FullTime');
    const selection = market?.selections.find(item => item.code === wanted && item.active);
    return selection && !event.suspended ? { market, selection } : null;
}
