import { qrcode } from '../../../lib/qrcode/qrcode.js';

export function qrPath(text) {
    const code = qrcode(0, 'M');
    code.addData(text);
    code.make();
    const size = code.getModuleCount();
    let path = '';
    for (let row = 0; row < size; row++) {
        for (let column = 0; column < size; column++) {
            if (code.isDark(row, column)) {
                path += `M${column + 2} ${row + 2}h1v1h-1z`;
            }
        }
    }

    return { path, size: size + 4 };
}
