const status = document.querySelector('.splash-status');
const splash = status?.closest('.splash');

// Only the two embedded PNGs and the deliberately invalid byte stream are inputs.
// Keep the optional SVG pipeline in the published bundle but out of startup.
const optionalAssemblies = new Set([
    'Svg.Custom.dll', 'Svg.Model.dll', 'Svg.SceneGraph.dll', 'ExCSS.dll', 'ShimSkiaSharp.dll',
    'System.Xml.Linq.dll', 'System.Private.Xml.Linq.dll', 'System.Private.Xml.dll',
]);

const slowStart = setTimeout(() => {
    if (status) status.textContent = 'Preview is taking longer than expected. Reload to retry.';
}, 120000);

try {
    const { default: createDotnetRuntime } = await import('./_framework/dotnet.js');
    const runtime = await createDotnetRuntime({
        onConfigLoaded({ resources }) {
            if (!resources?.assembly) return;
            const lazy = resources.lazyAssembly ??= [];
            resources.assembly = resources.assembly.filter(asset => {
                if (!optionalAssemblies.has(asset.virtualPath)) return true;
                lazy.push(asset);
                return false;
            });
        },
        onDownloadResourceProgress(loaded, total) {
            if (status) status.textContent = loaded < total
                ? `Loading preview… ${loaded} / ${total}`
                : 'Starting preview…';
        },
    });
    const config = runtime.getConfig();
    await runtime.runMain(config.mainAssemblyName, [globalThis.location.href]);
    splash?.classList.add('splash-close');
} catch (error) {
    console.error('[AsyncImage_Load] startup failed', error);
    splash?.classList.remove('splash-close');
    if (status) {
        status.textContent = 'Unable to load preview.';
    }
} finally {
    clearTimeout(slowStart);
}
