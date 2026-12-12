import { dotnet } from './_framework/dotnet.js';

const preferenceKey = 'AtomUIManualExamples.Theme_DesignLanguages.v1';
globalThis.atomUiManualDesignLanguages = {
    read() {
        try {
            return localStorage.getItem(preferenceKey);
        } catch {
            return null;
        }
    },
    write(value) {
        try {
            localStorage.setItem(preferenceKey, value);
            return true;
        } catch {
            return false;
        }
    }
};

const status = document.querySelector('.splash-status');
const splash = status?.closest('.splash');

try {
    const runtime = await dotnet
        .withApplicationArgumentsFromQuery()
        .create();
    const config = runtime.getConfig();
    await runtime.runMain(config.mainAssemblyName, [globalThis.location.href]);
    splash?.classList.add('splash-close');
} catch (error) {
    console.error('[Theme_DesignLanguages] startup failed', error);
    splash?.classList.remove('splash-close');
    if (status) {
        status.textContent = 'Unable to load preview.';
    }
}
