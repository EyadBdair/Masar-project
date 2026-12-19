export type Role = 'Student' | 'Admin';
export type OpportunityStatus = 'Draft' | 'Published' | 'Closed';
export type ApplicationStatus = 'Submitted' | 'Under Review' | 'Accepted' | 'Rejected';

export const APPLICATION_STATUSES: ApplicationStatus[] = [
  'Submitted',
  'Under Review',
  'Accepted',
  'Rejected'
];

export interface User {
  id: number;
  role: Role;
  fullName: string;
  email: string;
  phone: string;
  institution: string;
  major: string;
  skills: string;
  experience: string; // the experiences as one line of text, for display
  experiences: Experience[];
  cvFileName: string;
}

export interface Experience {
  title: string;
  organization: string;
  startDate: string; // YYYY-MM-DD or empty
  endDate: string;
}

export interface OpportunityType {
  id: number;
  name: string; // Internship, Training...
}

export interface PortalStats {
  opportunities: number;
  companies: number;
  students: number;
  applications: number;
}

export interface Category {
  id: number;
  name: string;
  description: string;
}

export interface Company {
  id: number;
  name: string;
  location: string;
  email: string;
  phone: string;
  website: string;
  description: string;
}

export interface Opportunity {
  id: number;
  title: string;
  companyId: number;
  categoryId: number;
  location: string;
  typeId: number;
  type: string; // name of the type
  duration: string;
  deadline: string; // ISO date: YYYY-MM-DD
  description: string;
  skills: string[];
  qualifications: string[];
  status: OpportunityStatus;
}

export interface Application {
  id: number;
  studentId: number;
  opportunityId: number;
  coverLetter: string;
  submittedAt: string; // ISO date-time
  status: ApplicationStatus;
}

/** Opportunity with its company and category already resolved, ready for display. */
export interface OpportunityView extends Opportunity {
  companyName: string;
  companyInitial: string;
  categoryName: string;
  colorClass: string;
  expired: boolean;
  open: boolean; // Published AND not expired
}
