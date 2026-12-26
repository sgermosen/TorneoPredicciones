import { h, render, Fragment, createContext } from '../../../lib/preact/preact.js';
import htm from '../../../lib/htm/htm.js';

export { h, render, Fragment, createContext };
export { useCallback, useContext, useEffect, useId, useLayoutEffect, useMemo, useReducer, useRef, useState } from '../../../lib/preact/hooks.js';

export const html = htm.bind(h);

export function classes(...names) {
    return names.filter(Boolean).join(' ');
}
