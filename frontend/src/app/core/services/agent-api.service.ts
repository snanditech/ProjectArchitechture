import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { APP_CONFIG } from '../config/app-config';
import {
  InvokeToolRequest,
  InvokeToolResponse,
  McpToolDefinition,
  McpServerOverview
} from '../models/mcp-server';

@Injectable({ providedIn: 'root' })
export class AgentApiService {
  private readonly httpClient = inject(HttpClient);
  private readonly config = inject(APP_CONFIG);
  private readonly baseUrl = `${this.config.api.baseUrl}/api/agent`;

  getOverview() {
    return this.httpClient.get<McpServerOverview>(`${this.baseUrl}/overview`);
  }

  getCatalog() {
    return this.httpClient.get<McpToolDefinition[]>(`${this.baseUrl}/catalog`);
  }

  invokeTool(request: InvokeToolRequest) {
    return this.httpClient.post<InvokeToolResponse>(
      `${this.baseUrl}/tools/invoke`,
      request
    );
  }
}
