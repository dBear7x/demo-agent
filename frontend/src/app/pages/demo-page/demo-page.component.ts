import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnDestroy, computed, inject, signal } from '@angular/core';
import { finalize, switchMap, takeWhile, timer } from 'rxjs';
import { DecompositionState, LoadedSignal, ReconstructedSineComponent } from '../../models/demo.models';
import { DemoApiService } from '../../services/demo-api.service';
import { MainPlotComponent } from '../../components/main-plot/main-plot.component';
import { ControlPanelComponent } from '../../components/control-panel/control-panel.component';
import { DecompositionPlotsComponent } from '../../components/decomposition-plots/decomposition-plots.component';

const PALETTE = [
  '#5470c6',
  '#91cc75',
  '#fac858',
  '#ee6666',
  '#73c0de',
  '#3ba272',
  '#fc8452',
  '#9a60b4',
  '#ea7ccc',
  '#6b7280'
];

@Component({
  selector: 'app-demo-page',
  imports: [MainPlotComponent, ControlPanelComponent, DecompositionPlotsComponent],
  templateUrl: './demo-page.component.html',
  styleUrl: './demo-page.component.css'
})
export class DemoPageComponent implements OnDestroy {
  private readonly api = inject(DemoApiService);
  private pollSub: { unsubscribe: () => void } | null = null;

  readonly loadedSignals = signal<LoadedSignal[]>([]);
  readonly selectedId = signal<string | null>(null);
  readonly decomp = signal<DecompositionState | null>(null);
  readonly resultComponents = signal<ReconstructedSineComponent[] | null>(null);

  readonly loadBusy = signal(false);
  readonly decomposeStartBusy = signal(false);

  readonly decompForPanel = computed(() => {
    const id = this.selectedId();
    if (!id) {
      return { status: 'idle' as const, err: null as string | null };
    }
    const d = this.decomp();
    if (!d || d.signalId !== id) {
      return { status: 'idle' as const, err: null as string | null };
    }
    return { status: d.status, err: d.error ?? null };
  });

  readonly canLoadDecompResult = computed(() => {
    const id = this.selectedId();
    const d = this.decomp();
    if (!id || !d || d.signalId !== id) return false;
    return d.status === 'succeeded' && d.components.length > 0;
  });

  private readonly isJobRunning = computed(() => {
    const s = this.decompForPanel().status;
    return s === 'pending' || s === 'running';
  });

  /** Used to disable 分解. */
  readonly decomposeDisabled = computed(
    () =>
      this.loadBusy() ||
      !this.selectedId() ||
      this.isJobRunning() ||
      this.decomposeStartBusy()
  );

  load(): void {
    this.loadBusy.set(true);
    this.api
      .generateSignal()
      .pipe(finalize(() => this.loadBusy.set(false)))
      .subscribe({
        next: (r) => {
          const idx = this.loadedSignals().length;
          const s: LoadedSignal = {
            id: r.signalId,
            shortId: r.signalId.length > 8 ? r.signalId.slice(0, 8) : r.signalId,
            samples: r.samples,
            createdAt: r.createdAtUtc,
            color: PALETTE[idx % PALETTE.length]
          };
          this.loadedSignals.update((list) => [...list, s]);
          this.selectedId.set(s.id);
          this.refreshDecomp(s.id);
        },
        error: (e) => console.error('Load failed', e)
      });
  }

  onSelect(id: string): void {
    this.stopPoll();
    this.selectedId.set(id || null);
    this.resultComponents.set(null);
    if (id) {
      this.refreshDecomp(id);
    } else {
      this.decomp.set(null);
    }
  }

  decompose(): void {
    const id = this.selectedId();
    if (!id) return;
    this.resultComponents.set(null);
    this.decomposeStartBusy.set(true);
    this.api.startDecomposition(id).subscribe({
      next: (res) => {
        this.decomp.set({
          jobId: res.jobId,
          signalId: res.signalId,
          status: res.status,
          components: []
        } as DecompositionState);
        this.decomposeStartBusy.set(false);
        this.startPoll(id);
      },
      error: (e) => {
        console.error('Decompose start failed', e);
        this.decomposeStartBusy.set(false);
      }
    });
  }

  private refreshDecomp(signalId: string): void {
    this.stopPoll();
    this.api.getDecomposition(signalId).subscribe({
      next: (d) => {
        this.decomp.set(d);
        if (d.status === 'pending' || d.status === 'running') {
          this.startPoll(signalId);
        }
      },
      error: (e: HttpErrorResponse) => {
        if (e.status === 404) {
          this.decomp.set(null);
        } else {
          console.error('Get decomp failed', e);
        }
      }
    });
  }

  private startPoll(signalId: string): void {
    this.stopPoll();
    this.pollSub = timer(0, 1000)
      .pipe(
        switchMap(() => this.api.getDecomposition(signalId)),
        // Emit first terminal status (succeeded/failed) then stop; inclusive=true keeps the last non-running emission.
        takeWhile((d) => d.status === 'pending' || d.status === 'running', true)
      )
      .subscribe((d) => {
        this.decomp.set(d);
        if (d.status === 'succeeded' || d.status === 'failed') {
          this.stopPoll();
        }
      });
  }

  private stopPoll(): void {
    this.pollSub?.unsubscribe();
    this.pollSub = null;
  }

  showDecompositionResult(): void {
    const d = this.decomp();
    if (d?.status === 'succeeded' && d.components.length) {
      this.resultComponents.set([...d.components]);
    }
  }

  ngOnDestroy(): void {
    this.stopPoll();
  }
}
