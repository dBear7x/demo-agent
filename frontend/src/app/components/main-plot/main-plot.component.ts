import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { NgxEchartsDirective } from 'ngx-echarts';
import type { EChartsOption } from 'echarts';
import { LoadedSignal } from '../../models/demo.models';

@Component({
  selector: 'app-main-plot',
  imports: [NgxEchartsDirective],
  template: `
    <div
      class="chart-wrap"
      echarts
      [initOpts]="{ height: 420 }"
      [options]="options()"
      (chartInit)="onChartInit($event)"
    ></div>
  `,
  styles: [
    `
      :host {
        display: block;
        min-height: 420px;
        width: 100%;
      }
      .chart-wrap {
        width: 100%;
        height: 420px;
      }
    `
  ],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MainPlotComponent {
  readonly signals = input<LoadedSignal[]>([]);
  readonly selectedId = input<string | null>(null);
  readonly select = output<string>();

  onChartInit(chart: unknown): void {
    const ec = chart as { on: (t: string, h: (p: { componentType?: string; seriesName?: string }) => void) => void };
    ec.on('click', (params) => {
      if (params.componentType === 'series' && params.seriesName) {
        this.select.emit(params.seriesName);
      }
    });
  }

  options(): EChartsOption {
    const list = this.signals();
    const selected = this.selectedId();
    const series = list.map((s) => {
      const isSel = s.id === selected;
      return {
        name: s.id,
        type: 'line' as const,
        showSymbol: false,
        smooth: true,
        emphasis: { focus: 'series' as const },
        lineStyle: {
          color: s.color,
          width: isSel ? 3 : 1.5,
          opacity: isSel ? 1 : 0.45
        },
        data: s.samples.map((p) => [p.x, p.y])
      };
    });

    return {
      animation: true,
      grid: { left: 48, right: 24, top: 40, bottom: 40, containLabel: true },
      tooltip: { trigger: 'axis' as const },
      legend: {
        type: 'scroll',
        top: 0,
        data: list.map((s) => s.id)
      },
      xAxis: {
        type: 'value' as const,
        name: 'x',
        min: -6.5,
        max: 6.5
      },
      yAxis: { type: 'value' as const, name: 'y', scale: true },
      series
    };
  }
}
