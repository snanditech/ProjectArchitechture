export interface McpServerOverview {
  serverName: string;
  baseUrl: string;
  enabled: boolean;
  supportedOperations: string[];
  connectors: McpConnector[];
  allowedToolNamespaces: string[];
}

export interface McpConnector {
  name: string;
  namespace: string;
  description: string;
  enabled: boolean;
}

export interface McpToolDefinition {
  name: string;
  title: string;
  description: string;
  connector: string;
  exampleArguments: string;
}

export interface InvokeToolRequest {
  toolName: string;
  arguments?: Record<string, unknown>;
}

export interface InvokeToolResponse {
  success: boolean;
  errorMessage: string | null;
  payload: unknown;
}
