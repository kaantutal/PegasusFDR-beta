<?php
// PegasusFDR download and usage. Separate from About Us / management.
$fdrVersion = '0.2.9';
$manifestPath = dirname(__DIR__).'/httpdocs/downloads/version.json';
if (is_readable($manifestPath) && filesize($manifestPath) <= 65536) {
    $manifest = json_decode((string)file_get_contents($manifestPath), true);
    if (is_array($manifest) && is_string($manifest['version'] ?? null)
        && preg_match('/^(?:0|[1-9][0-9]*)\.(?:0|[1-9][0-9]*)\.(?:0|[1-9][0-9]*)$/D', $manifest['version'])
        && ($manifest['file'] ?? '') === 'PegasusFDR-'.$manifest['version'].'-Setup.exe') {
        $fdrVersion = $manifest['version'];
    }
}
$fdrFile = 'PegasusFDR-'.$fdrVersion.'-Setup.exe';
$fdrPath = dirname(__DIR__).'/httpdocs/downloads/'.$fdrFile;
$fdrAvailable = is_file($fdrPath) && is_readable($fdrPath) && filesize($fdrPath) > 0;
$fdrHref = rtrim($config['base_url'], '/').'/downloads/'.$fdrFile;
panel('FDR • Flight Data Recorder');
?>
<div class="about-tabs info-tabs" role="navigation" aria-label="FDR navigation">
    <?php foreach ($fdrTabs as $key => $label): ?>
        <a class="<?= $key === $fdrTab ? 'is-active' : '' ?>" href="<?= e(url('fdr', ['tab' => $key])) ?>" <?= $key === $fdrTab ? 'aria-current="page"' : '' ?>><?= e(strtoupper($label)) ?></a>
    <?php endforeach; ?>
</div>
<div class="fdr-page info-fdr">
    <div class="fdr-page-badge protected" role="img" aria-label="Virtual Pegasus Airlines wings" style="background-image:url('<?= e(asset('wings')) ?>')"></div>
    <h3>PegasusFDR V<?= e($fdrVersion) ?> Beta</h3>
    <?php if ($fdrTab === 'download'): ?>
        <p>Flight Data Recorder for Windows 64-bit.</p>
        <div class="tablewrap"><table class="about-table">
            <thead><tr><th>Package</th><th>Version</th><th>Availability</th><th>Size</th></tr></thead>
            <tbody><tr><td>PegasusFDR Installer</td><td><?= e($fdrVersion) ?> Beta</td><td><?= $fdrAvailable ? 'Available' : 'Installer pending' ?></td><td><?= $fdrAvailable ? e(number_format(filesize($fdrPath)/1048576, 1).' MB') : '—' ?></td></tr></tbody>
        </table></div>
        <p class="info-note">Beta build for testing. Simulator compatibility, live tracking and automatic flight reports are not yet fully verified. Installer is not digitally signed.</p>
        <p><?php if ($fdrAvailable): ?>
            <a class="classicbutton" href="<?= e($fdrHref) ?>" download>Download PegasusFDR</a>
        <?php else: ?><span>Download will appear when the installer is uploaded.</span><?php endif; ?>
        <a class="classicbutton" href="<?= e(url('fdr', ['tab' => 'usage'])) ?>">View Usage</a></p>
    <?php else: ?>
        <p>Supported simulator targets: MSFS 2020 / 2024 via FSUIPC7 and X-Plane 11 / 12 via XPUIPC. Actual compatibility depends on the simulator, aircraft add-on and IPC version.</p>
        <div class="info-steps"><ol>
            <li>Download and install PegasusFDR on Windows.</li>
            <li>Install the appropriate simulator connector separately.</li>
            <li>Sign in with your active pilot account and book a flight in the Dispatch Centre.</li>
            <li>In the simulator, connect PegasusFDR and satisfy the pre-flight checks.</li>
            <li>Use Start Flight and End Flight to test the recording and automatic PIREP workflow.</li>
        </ol></div>
        <p class="info-note">The website ACARS V0.2.2 update is required for live tracking and automatic PIREPs. Beta features require end-to-end testing.</p>
        <p><?php if ($me): ?><a class="classicbutton" href="<?= e(url('dispatch')) ?>">Dispatch Centre</a><?php endif; ?>
        <a class="classicbutton" href="<?= e(url('fdr', ['tab' => 'download'])) ?>">Download</a></p>
    <?php endif; ?>
</div>
<?php endpanel(); ?>
