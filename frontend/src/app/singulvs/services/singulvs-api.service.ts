import { HttpClient, HttpResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { SINGULVS_CONFIG } from '../singulvs.config';
import { Conversation, InputMode, SendMessageResult } from '../models/singulvs.models';

@Injectable({ providedIn: 'root' })
export class SingulvsApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${inject(SINGULVS_CONFIG).apiBaseUrl}/conversations`;

  start(): Observable<Conversation> {
    return this.http.post<Conversation>(this.baseUrl, {});
  }

  get(conversationId: string): Observable<Conversation> {
    return this.http.get<Conversation>(`${this.baseUrl}/${conversationId}`);
  }

  send(conversationId: string, text: string, inputMode: InputMode): Observable<SendMessageResult> {
    return this.http.post<SendMessageResult>(`${this.baseUrl}/${conversationId}/messages`, { text, inputMode });
  }

  exportExcel(conversationId: string, messageId: string): Observable<HttpResponse<Blob>> {
    return this.http.get(`${this.baseUrl}/${conversationId}/messages/${messageId}/export/xlsx`, {
      observe: 'response',
      responseType: 'blob'
    });
  }

  archive(conversationId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${conversationId}`);
  }
}
