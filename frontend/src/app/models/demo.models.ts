export interface SignalPoint {
  x: number;
  y: number;
}

export interface GenerateSignalResponse {
  signalId: string;
  createdAtUtc: string;
  sampleCount: number;
  samples: SignalPoint[];
}

export type DecompositionStatus = 'pending' | 'running' | 'succeeded' | 'failed';

export interface ReconstructedSineComponent {
  index: number;
  dftBin: number;
  samples: SignalPoint[];
}

export interface DecompositionState {
  jobId: string;
  signalId: string;
  status: DecompositionStatus;
  startedAtUtc?: string;
  completedAtUtc?: string;
  error?: string;
  components: ReconstructedSineComponent[];
}

export interface StartDecompositionResponse {
  jobId: string;
  signalId: string;
  status: DecompositionStatus;
  message?: string;
}

export interface LoadedSignal {
  id: string;
  /** Short label for legend (first 8 chars of id) */
  shortId: string;
  samples: SignalPoint[];
  createdAt: string;
  color: string;
}
