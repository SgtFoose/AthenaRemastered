/**
 * Athena Remastered extension: fades contacts drawn at their last known position.
 *
 * Pipeline: Mission/filterVisible.sqf freezes a lost contact ("last known position",
 * visibility mode 2) -> getUpdates.sqf sends how much of its memory time has passed ->
 * the backend passes it on as `lastKnownAge` -> this layer lowers the marker's opacity.
 * The game removes the contact when the time is up; this file only changes how it looks.
 *
 * The shared core (src/core/, copied from Athena Web 2) draws the markers and knows
 * nothing about fading. It redraws all of them on every frame, so this layer listens
 * for markers being added to the map and recognises a faded contact by its pane and
 * its exact position. Goes into AthenaMap's `mapExtensions`.
 */
import { useLayoutEffect, useRef } from 'react';
import { useMap } from 'react-leaflet';
import L from 'leaflet';
import type { Unit, Vehicle } from '../core/types/game';

/**
 * Field that AR's backend adds to units and vehicles; not in the shared core types.
 * 0 or missing = live position, 1 = the contact is about to be removed.
 */
type WithLastKnownAge = { lastKnownAge?: number };

/** Opacity just before a contact disappears: faint, but still visible on a bright map. */
const MIN_OPACITY = 0.15;

/** Core panes that hold the markers and labels of units, vehicles and groups. */
const CONTACT_PANES = new Set(['athena-unit', 'athena-vehicle', 'athena-group']);

/** Map key of a position. The core computes marker positions with the same formula. */
const positionKey = (lat: number, lng: number) => `${lat},${lng}`;

/**
 * Opacity per marker position, for every contact at its last known position.
 * A live unit or vehicle at exactly the same spot wins, so it never fades by accident.
 */
function fadedPositions(units: Record<string, Unit>, vehicles: Record<string, Vehicle>, worldSize: number): Map<string, number> {
  const faded = new Map<string, number>();
  const live = new Set<string>();
  const scale = 100 / worldSize;
  const add = (item: (Unit | Vehicle) & WithLastKnownAge) => {
    const key = positionKey(item.posY * scale, item.posX * scale);
    const age = Math.min(1, Math.max(0, item.lastKnownAge ?? 0));
    if (age > 0) faded.set(key, 1 - age * (1 - MIN_OPACITY));
    else live.add(key);
  };
  Object.values(vehicles).forEach(add);
  // A mounted unit has no marker of its own: its vehicle decides.
  Object.values(units).filter(u => !vehicles[u.vehicleId]).forEach(add);
  live.forEach(key => faded.delete(key));
  return faded;
}

interface LastKnownFadeLayerProps {
  units: Record<string, Unit>;
  vehicles: Record<string, Vehicle>;
  /** World size in metres. */
  worldSize: number;
}

/** Renders nothing itself; sets the opacity of the core's markers. */
export function LastKnownFadeLayer({ units, vehicles, worldSize }: LastKnownFadeLayerProps) {
  const map = useMap();
  const fadedRef = useRef<Map<string, number>>(new Map());

  // Both are layout effects: they run before the core's normal effects draw the markers.
  // So the listener is there for the very first frame and sees the values of this frame;
  // with a normal effect, faded contacts were briefly opaque when the map opened.
  useLayoutEffect(() => {
    fadedRef.current = fadedPositions(units, vehicles, worldSize);
  }, [units, vehicles, worldSize]);

  useLayoutEffect(() => {
    const onLayerAdd = ({ layer }: L.LayerEvent) => {
      if (fadedRef.current.size === 0 || !(layer instanceof L.Marker)) return;
      if (!CONTACT_PANES.has(layer.options.pane ?? '')) return;
      const { lat, lng } = layer.getLatLng();
      const opacity = fadedRef.current.get(positionKey(lat, lng));
      if (opacity !== undefined) layer.setOpacity(opacity);
    };
    map.on('layeradd', onLayerAdd);
    return () => { map.off('layeradd', onLayerAdd); };
  }, [map]);

  return null;
}
