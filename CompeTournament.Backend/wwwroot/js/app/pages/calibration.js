import { html } from '../core/dom.js';
import { query, useApi } from '../core/api.js';
import { count, number, share } from '../core/format.js';
import { setSearch, useSearch, useTitle } from '../core/router.js';
import { sportIcon } from '../core/sports.js';
import { StatTile } from '../ui/chart.js';
import { Segmented, Tabs } from '../ui/controls.js';
import { Empty, Loader } from '../ui/feedback.js';
import { ReliabilityChart } from '../ui/reliability.js';

const periods = [
    { value: 30, label: '30 días' },
    { value: 90, label: '90 días' },
    { value: 365, label: '1 año' }
];

export default function Calibration() {
    useTitle('Las cuotas, a prueba');
    const search = useSearch();
    const sport = search.get('deporte') ?? 'all';
    const days = Number(search.get('dias')) || 90;
    const simulated = search.has('simulados');
    const request = useApi(query('calibration', { days, simulated, sport: sport === 'all' ? null : sport }));

    return html`
        <h1 class="page-title">Las cuotas, a prueba</h1>
        <p class="page-intro">Si una cuota dice que algo pasa 6 de cada 10 veces, debería pasar 6 de cada 10 veces. Aquí comparamos la cuota de cada evento justo antes de empezar con lo que ocurrió después.</p>
        <div class="page-filters">
            <${Segmented} label="Eventos" value=${simulated} onChange=${value => setSearch({ simulados: value ? 'si' : null, deporte: null })}
                options=${[{ value: false, label: 'Reales' }, { value: true, label: 'Simulados' }]} />
            <${Segmented} label="Período" value=${days} onChange=${value => setSearch({ dias: value === 90 ? null : value })} options=${periods} />
        </div>
        <${Loader} request=${request} lines=${3} height=${140}>
            ${data => html`
                ${data.sports.length > 1 && html`<${SportTabs} codes=${data.sports} value=${sport} />`}
                ${data.selections === 0
                    ? html`
                        <${Empty} icon="chart-bar" title="Todavía no hay resultados para comparar">
                            ${simulated ? 'Cuando terminen eventos simulados, aquí verás si las cuotas se cumplieron.' : 'Cuando terminen eventos reales, aquí verás si las cuotas se cumplieron.'}
                        </${Empty}>`
                    : html`<${Report} data=${data} />`}`}
        </${Loader}>`;
}

function SportTabs({ codes, value }) {
    const sports = useApi('sportsbook/sports');
    const options = codes
        .map(code => ({ value: code, label: sports.data?.find(item => item.code === code)?.name ?? '', icon: sportIcon(code) }))
        .sort((a, b) => a.label.localeCompare(b.label));
    return html`<${Tabs} label="Deporte" value=${value} onChange=${code => setSearch({ deporte: code === 'all' ? null : code })} options=${[{ value: 'all', label: 'Todos' }, ...options]} />`;
}

function Report({ data }) {
    const right = data.buckets.filter(bucket => bucket.isWithinRange).length;
    return html`
        <div class="stats">
            <${StatTile} label="Tramos que se cumplen" value=${`${right} de ${data.buckets.length}`} note="Caen dentro de lo normal" />
            <${StatTile} label="Diferencia media" value=${`${(data.averageGap * 100).toFixed(1)} puntos`} note="Entre la cuota y lo que pasó" />
            <${StatTile} label="Mejor que adivinar" value=${data.skill > 0 ? share(data.skill) : 'No'} note="Menos error que dar a todos lo mismo" />
            <${StatTile} label="Opciones medidas" value=${number(data.selections)} note=${`En ${count(data.events, 'evento', 'eventos')}`} />
        </div>
        <section class="card calibration is-series-1">
            <h2 class="section-title">Lo que decía la cuota y lo que pasó</h2>
            <${ReliabilityChart} buckets=${data.buckets} label="Porcentaje que decía la cuota contra porcentaje de veces que pasó" />
            <ul class="legend">
                <li><span class="calibration-key is-ok"></span>Se cumple</li>
                <li><span class="calibration-key is-off"></span>No se cumple</li>
                <li><span class="calibration-key is-band"></span>Diferencia normal del azar</li>
                <li><span class="calibration-key is-guide"></span>Cuota exacta</li>
            </ul>
            <p class="muted">Cada punto reúne opciones con una probabilidad parecida, y es más grande mientras más opciones tiene. Aunque las cuotas sean buenas, 1 de cada 20 puntos cae fuera de la franja por azar.</p>
        </section>`;
}
