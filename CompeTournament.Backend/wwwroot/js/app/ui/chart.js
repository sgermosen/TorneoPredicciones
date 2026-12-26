import { html, classes, useEffect, useMemo, useRef, useState } from '../core/dom.js';
import { Icon } from './icon.js';

const margin = { top: 12, right: 12, bottom: 26, left: 52 };

export function useWidth() {
    const box = useRef(null);
    const [width, setWidth] = useState(0);

    useEffect(() => {
        const observer = new ResizeObserver(([entry]) => setWidth(Math.floor(entry.contentRect.width)));
        observer.observe(box.current);
        return () => observer.disconnect();
    }, []);

    return [box, width];
}

function niceTicks(min, max, size = 3) {
    const raw = (max - min || Math.abs(max) || 1) / size;
    const power = 10 ** Math.floor(Math.log10(raw));
    const step = [1, 2, 2.5, 5, 10].find(item => item * power >= raw * 0.999) * power;
    const ticks = [];
    for (let value = Math.floor(min / step + 0.0001) * step; value < max + step * 0.999; value += step) {
        ticks.push(Number(value.toFixed(8)));
    }

    return ticks;
}

export function ChartBox({ label, legend, table, children }) {
    const [asTable, setAsTable] = useState(false);
    return html`
        <figure class="chart">
            <figcaption class="chart-head">
                ${legend?.length > 1
                    ? html`<ul class="legend">${legend.map((item, index) => html`<li key=${item.name}><span class=${`key is-series-${index + 1}`}></span>${item.name}${item.value !== undefined && html` <strong>${item.value}</strong>`}</li>`)}</ul>`
                    : html`<span class="sr-only">${label}</span>`}
                <button type="button" class="link is-quiet" aria-pressed=${asTable ? 'true' : 'false'} onClick=${() => setAsTable(!asTable)}>
                    <${Icon} name=${asTable ? 'chart-line' : 'table'} size=${16} />${asTable ? 'Ver gráfico' : 'Ver tabla'}
                </button>
            </figcaption>
            ${asTable ? html`<div class="table-scroll">${table}</div>` : children}
        </figure>`;
}

export function StepChart({ series, formatValue, formatTime, label, height = 180, step = true }) {
    const [box, width] = useWidth();
    const [active, setActive] = useState(null);
    const shown = series.slice(0, 3);
    const times = useMemo(() => [...new Set(shown.flatMap(item => item.points.map(point => point.at)))].sort((a, b) => a - b), [series]);
    const values = shown.flatMap(item => item.points.map(point => point.value));
    const ticks = niceTicks(Math.min(...values), Math.max(...values));
    const [low, high] = [ticks[0], ticks[ticks.length - 1]];
    const [first, last] = [times[0], times[times.length - 1]];
    const plotWidth = Math.max(0, width - margin.left - margin.right);
    const plotHeight = height - margin.top - margin.bottom;
    const x = at => margin.left + (last === first ? plotWidth : (at - first) / (last - first) * plotWidth);
    const y = value => margin.top + (1 - (value - low) / (high - low || 1)) * plotHeight;
    const valueAt = (item, at) => [...item.points].reverse().find(point => point.at <= at)?.value;

    function path(item) {
        const points = item.points.map(point => [x(point.at), y(point.value)]);
        const line = points.map(([px, py], index) => index === 0 ? `M${px} ${py}` : step ? `H${px}V${py}` : `L${px} ${py}`).join('');
        return step ? `${line}H${x(last)}` : line;
    }

    function point(event) {
        const left = event.clientX - event.currentTarget.getBoundingClientRect().left;
        setActive(times.reduce((best, at, index) => Math.abs(x(at) - left) < Math.abs(x(times[best]) - left) ? index : best, 0));
    }

    function move(event) {
        const change = { ArrowRight: 1, ArrowLeft: -1 }[event.key];
        if (change) {
            event.preventDefault();
            setActive(Math.min(times.length - 1, Math.max(0, (active ?? times.length) + change)));
        }
    }

    const at = active === null ? null : times[active];
    const legend = shown.map(item => ({ name: item.name, value: formatValue(item.points[item.points.length - 1]?.value) }));
    const table = html`
        <table class="data">
            <thead><tr><th scope="col">Momento</th>${shown.map(item => html`<th scope="col" key=${item.name}>${item.name}</th>`)}</tr></thead>
            <tbody>${times.map(moment => html`<tr key=${moment}><th scope="row">${formatTime(moment)}</th>${shown.map(item => html`<td key=${item.name}>${formatValue(valueAt(item, moment))}</td>`)}</tr>`)}</tbody>
        </table>`;

    return html`
        <${ChartBox} label=${label} legend=${legend} table=${table}>
            <div class="chart-plot" ref=${box} style=${{ height: `${height}px` }}>
                ${width > 0 && html`
                    <svg width=${width} height=${height} role="img" aria-label=${label} tabindex="0"
                         onPointerMove=${point} onPointerDown=${point} onPointerLeave=${() => setActive(null)} onBlur=${() => setActive(null)} onKeyDown=${move}>
                        ${ticks.map(tick => html`
                            <g key=${tick}>
                                <line class="chart-grid" x1=${margin.left} x2=${width - margin.right} y1=${y(tick)} y2=${y(tick)} />
                                <text class="chart-tick" x=${margin.left - 8} y=${y(tick)} dy=".32em" text-anchor="end">${formatValue(tick)}</text>
                            </g>`)}
                        <text class="chart-tick" x=${margin.left} y=${height - 6}>${formatTime(first)}</text>
                        ${last !== first && html`<text class="chart-tick" x=${width - margin.right} y=${height - 6} text-anchor="end">${formatTime(last)}</text>`}
                        ${at !== null && html`<line class="chart-cross" x1=${x(at)} x2=${x(at)} y1=${margin.top} y2=${height - margin.bottom} />`}
                        ${shown.map((item, index) => html`
                            <g key=${item.name} class=${`is-series-${index + 1}`}>
                                <path class="chart-line" d=${path(item)} />
                                <circle class="chart-dot" r="4.5" cx=${x(at ?? last)} cy=${y(valueAt(item, at ?? last) ?? low)} />
                            </g>`)}
                    </svg>`}
                ${at !== null && html`
                    <div class=${classes('chart-tip', x(at) > width / 2 && 'is-left')} style=${{ left: `${x(at)}px` }} role="status">
                        <small>${formatTime(at)}</small>
                        ${shown.map((item, index) => html`<p key=${item.name}><span class=${`key is-series-${index + 1}`}></span><strong>${formatValue(valueAt(item, at))}</strong><span>${item.name}</span></p>`)}
                    </div>`}
            </div>
        </${ChartBox}>`;
}

export function ColumnChart({ points, formatValue, label, height = 180, valueName = 'Valor' }) {
    const [box, width] = useWidth();
    const [active, setActive] = useState(null);
    const values = points.map(point => point.value);
    const ticks = niceTicks(Math.min(0, ...values), Math.max(0, ...values, 1));
    const [low, high] = [ticks[0], ticks[ticks.length - 1]];
    const plotWidth = Math.max(0, width - margin.left - margin.right);
    const plotHeight = height - margin.top - margin.bottom;
    const band = plotWidth / Math.max(1, points.length);
    const thickness = Math.min(24, Math.max(2, band - 4));
    const y = value => margin.top + (1 - (value - low) / (high - low || 1)) * plotHeight;
    const every = Math.ceil(points.length / Math.max(1, Math.floor(plotWidth / 64)));

    function bar(value, left) {
        const radius = Math.min(4, thickness / 2, Math.abs(y(value) - y(0)));
        const [base, end] = [y(0), y(value)];
        const turn = value >= 0 ? radius : -radius;
        return `M${left} ${base}V${end + turn}Q${left} ${end} ${left + radius} ${end}H${left + thickness - radius}Q${left + thickness} ${end} ${left + thickness} ${end + turn}V${base}Z`;
    }

    const table = html`
        <table class="data">
            <thead><tr><th scope="col">Fecha</th><th scope="col">${valueName}</th></tr></thead>
            <tbody>${points.map(point => html`<tr key=${point.label}><th scope="row">${point.label}</th><td>${formatValue(point.value)}</td></tr>`)}</tbody>
        </table>`;

    return html`
        <${ChartBox} label=${label} table=${table}>
            <div class="chart-plot" ref=${box} style=${{ height: `${height}px` }}>
                ${width > 0 && html`
                    <svg width=${width} height=${height} role="group" aria-label=${label}>
                        ${ticks.map(tick => html`
                            <g key=${tick}>
                                <line class=${tick === 0 ? 'chart-axis' : 'chart-grid'} x1=${margin.left} x2=${width - margin.right} y1=${y(tick)} y2=${y(tick)} />
                                <text class="chart-tick" x=${margin.left - 8} y=${y(tick)} dy=".32em" text-anchor="end">${formatValue(tick)}</text>
                            </g>`)}
                        ${points.map((point, index) => {
                            const left = margin.left + index * band + (band - thickness) / 2;
                            return html`
                                <g key=${point.label} class=${classes('chart-column', point.value < 0 && 'is-below', active === index && 'is-active')}
                                   tabindex="0" role="img" aria-label=${`${point.label}: ${formatValue(point.value)}`}
                                   onPointerEnter=${() => setActive(index)} onPointerLeave=${() => setActive(null)} onFocus=${() => setActive(index)} onBlur=${() => setActive(null)}>
                                    <rect class="chart-hit" x=${margin.left + index * band} y=${margin.top} width=${band} height=${plotHeight} />
                                    ${point.value !== 0 && html`<path d=${bar(point.value, left)} />`}
                                    ${index % every === 0 && html`<text class="chart-tick" x=${left + thickness / 2} y=${height - 6} text-anchor="middle">${point.label}</text>`}
                                </g>`;
                        })}
                    </svg>`}
                ${active !== null && html`
                    <div class=${classes('chart-tip', active > points.length / 2 && 'is-left')} style=${{ left: `${margin.left + (active + 0.5) * band}px` }} role="status">
                        <small>${points[active].label}</small>
                        <p><strong>${formatValue(points[active].value)}</strong></p>
                    </div>`}
            </div>
        </${ChartBox}>`;
}

export function BarList({ rows, formatValue, label }) {
    const top = Math.max(...rows.map(row => Math.abs(row.value)), 1);
    return html`
        <ul class="bar-list" aria-label=${label}>
            ${rows.map(row => html`
                <li key=${row.name}>
                    <span class="bar-name">${row.name}${row.note && html` <small>${row.note}</small>`}</span>
                    <span class="bar-track"><span class=${classes('bar-fill', row.value < 0 && 'is-below')} style=${{ width: `${Math.abs(row.value) / top * 100}%` }}></span></span>
                    <span class="bar-value">${formatValue(row.value)}</span>
                </li>`)}
        </ul>`;
}

export function StatTile({ label, value, note, tone }) {
    return html`
        <div class="stat">
            <span class="stat-label">${label}</span>
            <strong class=${classes('stat-value', tone)}>${value}</strong>
            ${note && html`<small>${note}</small>`}
        </div>`;
}

export function Progress({ value, max = 1, label, tone = 'accent' }) {
    const share = Math.min(1, Math.max(0, (value || 0) / (max || 1)));
    return html`
        <div class=${classes('progress', `is-${tone}`)} role="progressbar" aria-label=${label} aria-valuemin="0" aria-valuemax=${max} aria-valuenow=${value}>
            <span style=${{ width: `${share * 100}%` }}></span>
        </div>`;
}
