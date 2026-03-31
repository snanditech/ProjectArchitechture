export interface WorkItem {
  id: string;
  title: string;
  description: string | null;
  status: string;
  createdUtc: string;
  updatedUtc: string;
}

export interface CreateWorkItemRequest {
  title: string;
  description?: string | null;
}
