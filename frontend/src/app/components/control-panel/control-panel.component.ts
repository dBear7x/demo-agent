import { NgClass } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { DecompositionStatus, LoadedSignal } from '../../models/demo.models';

@Component({
  selector: 'app-control-panel',
  imports: [NgClass],
  templateUrl: './control-panel.component.html',
  styleUrl: './control-panel.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ControlPanelComponent {
  readonly signals = input<LoadedSignal[]>([]);
  readonly selectedId = input<string | null>(null);
  readonly status = input<DecompositionStatus | 'idle'>('idle');
  readonly error = input<string | null>(null);
  readonly canLoadResult = input(false);
  readonly loadBusy = input(false);
  readonly decomposeDisabled = input(true);
  readonly resultBusy = input(false);

  readonly loadClick = output<void>();
  readonly decomposeClick = output<void>();
  readonly loadResultClick = output<void>();
  readonly selectSignal = output<string>();

  readonly statusLabel = computed(() => {
    const s = this.status();
    if (s === null || s === 'idle') return '—';
    if (s === 'pending') return 'Pending';
    if (s === 'running') return 'Running';
    if (s === 'succeeded') return 'Succeeded';
    if (s === 'failed') return 'Failed';
    return String(s);
  });

  readonly statusClass = computed(() => {
    const s = this.status();
    return s ?? 'idle';
  });

  onSelect(ev: Event): void {
    const v = (ev.target as HTMLSelectElement).value;
    this.selectSignal.emit(v);
  }
}
