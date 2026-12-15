
export type LeadStatus =
  | "New"
  | "InContact"
  | "Closed";

export type LeadFilter =
  | "Todos"
  | LeadStatus;

export type LeadScope =
  | "all"
  | "mine"
  | "team";

export interface Lead {
  leadId: number;
  realEstateId: number | null;
  consultantId: number | null;
  clientName: string;
  email: string;
  phone: string;
  message: string;
  status: string;
  createdAt: string;
}

export interface UpdateLeadStatusRequest {
  newStatus: LeadStatus;
}

export interface AssignLeadRequest {
  consultantId: number;
}