import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { NgxEchartsDirective } from 'ngx-echarts';
import type { EChartsOption } from 'echarts';
import { ReconstructedSineComponent } from '../../models/demo.models';

@Component({
  selector: 'app-decomposition-plots',
  imports: [NgxEchartsDirective],
  templateUrl: './decomposition-plots.component.html',
  styleUrl: './decomposition-plots.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DecompositionPlotsComponent {
  readonly components = input<ReconstructedSineComponent[]>([]);

  optionFor(c: ReconstructedSineComponent): EChartsOption {
    return {
      animation: true,
      title: {
        text: `分量 #${c.index + 1} (bin ${c.dftBin})`,
        left: 8,
        top: 4,
        textStyle: { fontSize: 12 }
      },
      grid: { left: 48, right: 12, top: 36, bottom: 28, containLabel: true },
      xAxis: { type: 'value', min: -6.5, max: 6.5, name: 'x' },
      yAxis: { type: 'value', name: 'y', scale: true },
      series: [
        {
          type: 'line',
          showSymbol: false,
          smooth: true,
          data: c.samples.map((p) => [p.x, p.y]),
          lineStyle: { width: 1.5, color: '#5470c6' }
        }
      ]
    };
  }
}
