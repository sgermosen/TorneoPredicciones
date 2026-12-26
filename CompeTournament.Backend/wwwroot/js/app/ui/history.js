import { html, useEffect, useState } from '../core/dom.js';
import { api } from '../core/api.js';
import { moment, useOdds } from '../core/format.js';
import { StepChart } from './chart.js';

export function OddsHistory({ market }) {
    const [series, setSeries] = useState(null);
    const format = useOdds();

    useEffect(() => {
        let active = true;
        const selections = market.selections.slice(0, 3);
        Promise.all(selections.map(selection => api.get(`sportsbook/selections/${selection.id}/history`)))
            .then(answers => active && setSeries(answers.map((points, index) => ({
                name: selections[index].name,
                points: points.map(point => ({ at: new Date(point.changedAt).getTime(), value: point.odds }))
            }))))
            .catch(() => active && setSeries([]));
        return () => { active = false; };
    }, [market.id]);

    if (!series) {
        return html`<p class="muted" role="status">Cargando movimiento…</p>`;
    }

    if (series.every(item => item.points.length < 2)) {
        return html`<p class="muted">La cuota no se ha movido desde que abrió.</p>`;
    }

    return html`<${StepChart} series=${series} formatValue=${format} formatTime=${moment} label=${`Movimiento de la cuota: ${market.name}`} />`;
}
