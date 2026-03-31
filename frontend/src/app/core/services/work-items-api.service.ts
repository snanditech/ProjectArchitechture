import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { APP_CONFIG } from '../config/app-config';
import { CreateWorkItemRequest, WorkItem } from '../models/work-item';

@Injectable({ providedIn: 'root' })
export class WorkItemsApiService {
  private readonly httpClient = inject(HttpClient);
  private readonly config = inject(APP_CONFIG);
  private readonly baseUrl = `${this.config.api.baseUrl}/api/work-items`;

  list() {
    return this.httpClient.get<WorkItem[]>(this.baseUrl);
  }

  create(request: CreateWorkItemRequest) {
    return this.httpClient.post<WorkItem>(this.baseUrl, request);
  }

  complete(id: string) {
    return this.httpClient.patch<WorkItem>(`${this.baseUrl}/${id}/complete`, {});
  }
}
