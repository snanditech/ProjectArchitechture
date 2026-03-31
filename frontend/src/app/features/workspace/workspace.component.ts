import { CommonModule, DatePipe, JsonPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { AgentApiService } from '../../core/services/agent-api.service';
import { WorkItemsApiService } from '../../core/services/work-items-api.service';
import {
  InvokeToolResponse,
  McpServerOverview,
  McpToolDefinition
} from '../../core/models/mcp-server';
import { WorkItem } from '../../core/models/work-item';

@Component({
  selector: 'app-workspace',
  imports: [CommonModule, FormsModule, DatePipe, JsonPipe],
  templateUrl: './workspace.component.html',
  styleUrl: './workspace.component.scss'
})
export class WorkspaceComponent {
  private readonly workItemsApi = inject(WorkItemsApiService);
  private readonly agentApi = inject(AgentApiService);

  protected readonly workItems = signal<WorkItem[]>([]);
  protected readonly mcpOverview = signal<McpServerOverview | null>(null);
  protected readonly mcpToolCatalog = signal<McpToolDefinition[]>([]);
  protected readonly lastToolResponse = signal<InvokeToolResponse | null>(null);
  protected readonly loading = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected title = '';
  protected description = '';
  protected toolName = '';
  protected toolArguments = '{}';

  constructor() {
    void this.loadWorkspace();
  }

  protected async loadWorkspace(): Promise<void> {
    this.loading.set(true);
    this.errorMessage.set(null);

    try {
      const [workItems, mcpOverview, mcpCatalog] = await Promise.all([
        firstValueFrom(this.workItemsApi.list()),
        firstValueFrom(this.agentApi.getOverview()),
        firstValueFrom(this.agentApi.getCatalog())
      ]);

      this.workItems.set(workItems);
      this.mcpOverview.set(mcpOverview);
      this.mcpToolCatalog.set(mcpCatalog);

      if (!this.toolName && mcpCatalog.length > 0) {
        this.applyToolSelection(mcpCatalog[0].name);
      }
    } catch (error) {
      this.errorMessage.set(this.formatError(error));
    } finally {
      this.loading.set(false);
    }
  }

  protected async createWorkItem(): Promise<void> {
    if (!this.title.trim()) {
      this.errorMessage.set('Title is required before creating a work item.');
      return;
    }

    try {
      await firstValueFrom(
        this.workItemsApi.create({
          title: this.title,
          description: this.description || null
        })
      );

      this.title = '';
      this.description = '';
      await this.loadWorkspace();
    } catch (error) {
      this.errorMessage.set(this.formatError(error));
    }
  }

  protected async completeWorkItem(item: WorkItem): Promise<void> {
    try {
      await firstValueFrom(this.workItemsApi.complete(item.id));
      await this.loadWorkspace();
    } catch (error) {
      this.errorMessage.set(this.formatError(error));
    }
  }

  protected async invokeTool(): Promise<void> {
    try {
      const parsedArguments = JSON.parse(this.toolArguments) as Record<string, unknown>;
      const response = await firstValueFrom(
        this.agentApi.invokeTool({
          toolName: this.toolName,
          arguments: parsedArguments
        })
      );

      this.lastToolResponse.set(response);
    } catch (error) {
      this.errorMessage.set(this.formatError(error));
    }
  }

  protected applyToolSelection(toolName: string): void {
    this.toolName = toolName;

    const selectedTool = this.mcpToolCatalog().find((tool) => tool.name === toolName);
    if (selectedTool) {
      this.toolArguments = selectedTool.exampleArguments;
    }
  }

  private formatError(error: unknown): string {
    if (error instanceof Error) {
      return error.message;
    }

    return 'The request could not be completed. Check API and identity configuration.';
  }
}
