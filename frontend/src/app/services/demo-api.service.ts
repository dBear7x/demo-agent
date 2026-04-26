import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  DecompositionState,
  GenerateSignalResponse,
  StartDecompositionResponse
} from '../models/demo.models';

@Injectable({ providedIn: 'root' })
export class DemoApiService {
  private readonly http = inject(HttpClient);
  /** Match backend (see README). */
  private readonly baseUrl = 'http://localhost:5000';

  generateSignal(): Observable<GenerateSignalResponse> {
    return this.http.post<GenerateSignalResponse>(`${this.baseUrl}/api/signals/generate`, {});
  }

  startDecomposition(signalId: string): Observable<StartDecompositionResponse> {
    return this.http.post<StartDecompositionResponse>(`${this.baseUrl}/api/decompositions`, {
      signalId
    });
  }

  getDecomposition(signalId: string): Observable<DecompositionState> {
    return this.http.get<DecompositionState>(`${this.baseUrl}/api/decompositions/${signalId}`);
  }
}
