/**
 * Read-only "VISIBILITY" block in the right sidebar (AR-only): explains which units
 * the running mission lets the map show, so a map without distant enemies is not
 * mistaken for a bug.
 *
 * Data: SignalR `ServerSettings`, from `sendSettings.sqf`. The filtering happens in
 * game (`filterVisible.sqf`); nothing can be changed here on purpose, otherwise a
 * tablet could lift a mission maker's fog of war.
 */
import type { ArServerSettings } from '../adapter/useAthenaHub';

/**
 * Text per visibility mode; the numbers are defined in `getVisibilitySettings.sqf`.
 * @param spotter who has to spot the unit, e.g. "your side"
 */
function modeLabel(mode: number, rangeM: number, spotter: string): string {
  switch (mode) {
    case -1: return 'chosen by the mission';
    case 0:  return 'always';
    case 1:  return `when spotted by ${spotter} (live)`;
    case 2:  return `when spotted by ${spotter} (last known position)`;
    case 3:  return `within ${rangeM} m`;
    case 4:  return `when spotted by ${spotter} or within ${rangeM} m`;
    case 5:  return 'never';
    default: return `unknown mode ${mode}`;
  }
}

const rowStyle: React.CSSProperties = {
  display: 'flex', justifyContent: 'space-between', gap: 8, fontSize: 12, marginBottom: 3,
};

export function VisibilityStatus({ settings }: { settings: ArServerSettings }) {
  const { visOwn, visOthers, visRange, visSpottedBy, visThreshold } = settings;
  const usesSpotting = [visOwn, visOthers].some(mode => mode === 1 || mode === 2 || mode === 4);
  const rows = [
    // "Never" for the own side still leaves the player's own group on the map.
    { label: 'Own side', value: visOwn === 5 ? 'own group only' : modeLabel(visOwn, visRange, 'your group') },
    { label: 'Other sides', value: modeLabel(visOthers, visRange, visSpottedBy === 1 ? 'your group' : 'your side') },
  ];
  // Arma's knowsAbout scale; shown because players are asked to report it with a bug.
  if (usesSpotting) rows.push({ label: 'Threshold', value: `${visThreshold} of 4` });
  const hiddenSides = [
    !settings.showWest && 'WEST',
    !settings.showEast && 'EAST',
    !settings.showGuer && 'GUER',
    !settings.showCiv && 'CIV',
  ].filter(Boolean);
  // With "other sides: never" the list would only repeat that row.
  if (hiddenSides.length > 0 && visOthers !== 5) {
    rows.push({ label: 'Hidden', value: hiddenSides.join(', ') });
  }

  return (
    <>
      <div className="panel-header" title="Set by the mission (description.ext) or in CBA Addon Options">VISIBILITY</div>
      <div style={{ padding: '6px 8px' }}>
        {rows.map(r => (
          <div key={r.label} style={rowStyle}>
            <span style={{ color: '#888', whiteSpace: 'nowrap' }}>{r.label}</span>
            <span style={{ color: '#ccc', textAlign: 'right' }}>{r.value}</span>
          </div>
        ))}
      </div>
    </>
  );
}
