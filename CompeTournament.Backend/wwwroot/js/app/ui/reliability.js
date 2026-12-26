import { html, classes, useState } from '../core/dom.js';
import { count, share } from '../core/format.js';
import { ChartBox, useWidth } from './chart.js';

const height = 396;
const margin = { top: 30, right: 16, bottom: 46, left: 52 };
const ticks = [0, 0.25, 0.5, 0.75, 1];
const range = bucket => `De ${share(bucket.from)} a ${share(bucket.to)}`;

export function ReliabilityChart({ buckets, label }) {
    const [box, width] = useWidth();
    const [active, setActive] = useState(null);
    const plotWidth = Math.max(0, width - margin.left - margin.right);
    const plotHeight = height - margin.top - margin.bottom;
    const x = value => margin.left + value * plotWidth;
    const y = value => margin.top + (1 - value) * plotHeight;
    const most = Math.max(...buckets.map(bucket => bucket.selections), 1);
    const shown = active === null ? null : buckets[active];
    const band = [...buckets.map(bucket => [bucket.expected, bucket.high]), ...[...buckets].reverse().map(bucket => [bucket.expected, bucket.low])]
        .map(([left, top]) => `${x(left)},${y(top)}`)
        .join(' ');

    const table = html`
        <table class="data">
            <thead><tr><th scope="col">Lo que decía la cuota</th><th scope="col">Lo que pasó</th><th scope="col">Lo normal</th><th scope="col">Opciones</th></tr></thead>
            <tbody>${buckets.map(bucket => html`
                <tr key=${bucket.from}>
                    <th scope="row">${share(bucket.expected)}</th>
                    <td>${share(bucket.observed)}</td>
                    <td>${share(bucket.low)} a ${share(bucket.high)}</td>
                    <td>${bucket.selections}</td>
                </tr>`)}</tbody>
        </table>`;

    return html`
        <${ChartBox} label=${label} table=${table}>
            <div class="chart-plot" ref=${box} style=${{ height: `${height}px` }}>
                ${width > 0 && html`
                    <svg class="is-series-1" width=${width} height=${height} role="group" aria-label=${label}>
                        ${ticks.map(tick => html`
                            <g key=${tick}>
                                <line class="chart-grid" x1=${margin.left} x2=${width - margin.right} y1=${y(tick)} y2=${y(tick)} />
                                <text class="chart-tick" x=${margin.left - 8} y=${y(tick)} dy=".32em" text-anchor="end">${share(tick)}</text>
                                <text class="chart-tick" x=${x(tick)} y=${height - 28} text-anchor=${tick === 1 ? 'end' : 'middle'}>${share(tick)}</text>
                            </g>`)}
                        <text class="chart-tick" x="0" y="12">Lo que pasó</text>
                        <text class="chart-tick" x=${margin.left + plotWidth / 2} y=${height - 6} text-anchor="middle">Lo que decía la cuota</text>
                        <polygon class="chart-band" points=${band} />
                        <line class="chart-guide" x1=${x(0)} y1=${y(0)} x2=${x(1)} y2=${y(1)} />
                        ${buckets.map((bucket, index) => html`
                            <g key=${bucket.from} class=${classes('chart-point', !bucket.isWithinRange && 'is-off', active === index && 'is-active')}
                               tabindex="0" role="img" aria-label=${`${range(bucket)}: pasó ${share(bucket.observed)} de las veces`}
                               onPointerEnter=${() => setActive(index)} onPointerLeave=${() => setActive(null)} onFocus=${() => setActive(index)} onBlur=${() => setActive(null)}>
                                <circle class="chart-hit" r="22" cx=${x(bucket.expected)} cy=${y(bucket.observed)} />
                                <circle class="chart-mark" r=${4.5 + 6 * Math.sqrt(bucket.selections / most)} cx=${x(bucket.expected)} cy=${y(bucket.observed)} />
                            </g>`)}
                    </svg>`}
                ${shown && html`
                    <div class=${classes('chart-tip', x(shown.expected) > width / 2 && 'is-left')} style=${{ left: `${x(shown.expected)}px` }} role="status">
                        <small>${range(shown)}</small>
                        <p><strong>${share(shown.observed)}</strong><span>pasó</span></p>
                        <p><strong>${share(shown.expected)}</strong><span>decía la cuota</span></p>
                        <small>${count(shown.selections, 'opción', 'opciones')}</small>
                    </div>`}
            </div>
        </${ChartBox}>`;
}
