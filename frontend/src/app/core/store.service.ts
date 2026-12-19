import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { API_URL } from './api.config';
import { apiError } from './api-error';
import {
  Application,
  ApplicationStatus,
  Category,
  Company,
  Experience,
  Opportunity,
  OpportunityStatus,
  OpportunityType,
  OpportunityView,
  PortalStats,
  Role,
  User
} from './models';
import { SessionService } from './session.service';

const COLORS = ['blue', 'purple', 'green', 'orange', 'pink', 'teal'];

// ---------- Shapes returned by the API ----------
interface CategoryDto { categoryId: number; categoryName: string; categoryDescription: string | null }
interface CompanyDto {
  companyid: number; companyName: string | null; companyDescription: string | null; companyEmail: string | null;
  companyCreatedAt: string | null; companyWebsite: string | null; companyLocation: string | null; companyPhone: number | null;
}
interface TypeDto { opportunityTypeId: number; opportunityTypeName: string }
interface StatusDto { statusId: number; statusName: string }
interface OpportunityDto {
  opportunityId: number; opportunityTitle: string | null; opportunityDescription: string | null;
  opportunityLocation: string | null; isFeatured: boolean | null; opportunityDuration: string | null;
  qualifications: string | null; applicationDeadline: string | null; opportunityStatus: string | null;
  categoryId: number; opportunityTypeId: number; companyid: number; userId: number | null;
}
interface OpportunitySkillDto { opportunitySkillName: string; opportunityId: number }
interface ApplicationDto {
  applicationId: number; coverLetter: string | null; applicationDate: string | null;
  statusId: number; userId: number; opportunityId: number;
}
interface UserDto { userId: number; userEmail: string; userFullName: string | null; userPhone: string | null; userRole: Role }
interface ProfileDto { userId: number; studentUniversity: string | null; studentMajor: string | null; cvFilePath: string | null }
interface StudentSkillDto { skillName: string; userId: number }
interface ExperienceDto {
  experienceTitle: string | null; experienceOrganization: string | null;
  experienceStartdate: string | null; experienceEnddate: string | null; userId: number;
}

/**
 * The data shown by the pages, loaded from the API.
 * Reading is synchronous (signals); every change is sent to the API first and then the data is reloaded.
 */
@Injectable({ providedIn: 'root' })
export class StoreService {
  private http = inject(HttpClient);
  private session = inject(SessionService);

  private companyCreatedAt = new Map<number, string | null>();
  private statuses: StatusDto[] = [];

  readonly users = signal<User[]>([]); // admin only
  readonly categories = signal<Category[]>([]);
  readonly companies = signal<Company[]>([]);
  readonly types = signal<OpportunityType[]>([]);
  readonly opportunities = signal<Opportunity[]>([]);
  readonly applications = signal<Application[]>([]); // admin: all, student: their own
  readonly stats = signal<PortalStats>({ opportunities: 0, companies: 0, students: 0, applications: 0 });
  readonly loadError = signal('');

  // ---------- Loading ----------
  async refresh(): Promise<void> {
    const token = this.session.token();
    const role = this.session.user()?.role;
    try {
      const [publicData, privateData] = await Promise.all([
        this.fetchPublic(),
        role === 'Admin' ? this.fetchAdmin() : role === 'Student' ? this.fetchStudent() : null
      ]);
      if (token !== this.session.token()) {
        return; // logged in or out meanwhile: this answer belongs to the previous user
      }
      this.applyPublic(publicData);
      if (privateData) {
        this.statuses = privateData.statuses;
        this.applications.set(privateData.applications.map(a => this.toApplication(a)));
        this.users.set(privateData.users);
      } else {
        this.clearPrivate();
      }
      this.loadError.set('');
    } catch (error) {
      this.loadError.set(apiError(error));
    }
  }

  clearPrivate() {
    this.users.set([]);
    this.applications.set([]);
  }

  private async fetchPublic() {
    const [categories, companies, types, opportunities, skills, stats] = await Promise.all([
      this.get<CategoryDto[]>('Categories'),
      this.get<CompanyDto[]>('Company'),
      this.get<TypeDto[]>('OpportunityTypes'),
      this.get<OpportunityDto[]>('Opportunity'),
      this.get<OpportunitySkillDto[]>('OpportunitySkills'),
      this.get<PortalStats>('Stats')
    ]);
    return { categories, companies, types, opportunities, skills, stats };
  }

  private async fetchStudent() {
    const [statuses, applications] = await Promise.all([
      this.get<StatusDto[]>('ApplicationStatuses'),
      this.get<ApplicationDto[]>('Applications/My')
    ]);
    return { statuses, applications, users: [] as User[] };
  }

  private async fetchAdmin() {
    const [statuses, applications, users, profiles, skills, experiences] = await Promise.all([
      this.get<StatusDto[]>('ApplicationStatuses'),
      this.get<ApplicationDto[]>('Applications'),
      this.get<UserDto[]>('Users'),
      this.get<ProfileDto[]>('StudentProfiles'),
      this.get<StudentSkillDto[]>('StudentSkills'),
      this.get<ExperienceDto[]>('StudentExperiences')
    ]);
    return {
      statuses,
      applications,
      users: users.map((u): User => {
        const profile = profiles.find(p => p.userId === u.userId);
        const own: Experience[] = experiences
          .filter(e => e.userId === u.userId)
          .map(e => ({
            title: e.experienceTitle ?? '',
            organization: e.experienceOrganization ?? '',
            startDate: e.experienceStartdate?.slice(0, 10) ?? '',
            endDate: e.experienceEnddate?.slice(0, 10) ?? ''
          }));
        return {
          id: u.userId, role: u.userRole, fullName: u.userFullName ?? '', email: u.userEmail, phone: u.userPhone ?? '',
          institution: profile?.studentUniversity ?? '', major: profile?.studentMajor ?? '',
          skills: skills.filter(s => s.userId === u.userId).map(s => s.skillName).join(', '),
          experience: describeExperiences(own), experiences: own,
          cvFileName: cvDisplayName(profile?.cvFilePath)
        };
      })
    };
  }

  private applyPublic(data: Awaited<ReturnType<StoreService['fetchPublic']>>) {
    this.categories.set(
      data.categories.map(c => ({ id: c.categoryId, name: c.categoryName, description: c.categoryDescription ?? '' }))
    );
    this.companyCreatedAt = new Map(data.companies.map(c => [c.companyid, c.companyCreatedAt]));
    this.companies.set(
      data.companies.map(c => ({
        id: c.companyid, name: c.companyName ?? '', location: c.companyLocation ?? '', email: c.companyEmail ?? '',
        phone: showPhone(c.companyPhone), website: c.companyWebsite ?? '', description: c.companyDescription ?? ''
      }))
    );
    this.types.set(data.types.map(t => ({ id: t.opportunityTypeId, name: t.opportunityTypeName })));
    this.opportunities.set(
      data.opportunities.map(o => ({
        id: o.opportunityId, title: o.opportunityTitle ?? '', companyId: o.companyid, categoryId: o.categoryId,
        typeId: o.opportunityTypeId,
        type: data.types.find(t => t.opportunityTypeId === o.opportunityTypeId)?.opportunityTypeName ?? 'Other',
        location: o.opportunityLocation ?? '', duration: o.opportunityDuration ?? '',
        deadline: o.applicationDeadline?.slice(0, 10) ?? '', description: o.opportunityDescription ?? '',
        skills: data.skills.filter(s => s.opportunityId === o.opportunityId).map(s => s.opportunitySkillName),
        qualifications: (o.qualifications ?? '').split('\n').map(q => q.trim()).filter(Boolean),
        status: (o.opportunityStatus ?? 'Draft') as OpportunityStatus
      }))
    );
    this.stats.set(data.stats);
  }

  private toApplication(a: ApplicationDto): Application {
    return {
      id: a.applicationId, studentId: a.userId, opportunityId: a.opportunityId, coverLetter: a.coverLetter ?? '',
      submittedAt: a.applicationDate ?? '',
      status: showStatus(this.statuses.find(s => s.statusId === a.statusId)?.statusName ?? 'Submitted')
    };
  }

  private get<T>(path: string): Promise<T> {
    return firstValueFrom(this.http.get<T>(`${API_URL}/${path}`));
  }

  private post<T = unknown>(path: string, body: unknown): Promise<T> {
    return firstValueFrom(this.http.post<T>(`${API_URL}/${path}`, body));
  }

  private put(path: string, body: unknown): Promise<unknown> {
    return firstValueFrom(this.http.put(`${API_URL}/${path}`, body));
  }

  private delete(path: string): Promise<unknown> {
    return firstValueFrom(this.http.delete(`${API_URL}/${path}`));
  }

  // ---------- Users ----------
  getUser(id: number): User | undefined {
    return this.users().find(u => u.id === id);
  }

  /** The API checks the token, so a plain link would not work: fetch the file, then save it. */
  async downloadCv(userId: number, fileName: string): Promise<void> {
    const blob = await firstValueFrom(
      this.http.get(`${API_URL}/StudentProfiles/Cv/${userId}`, { responseType: 'blob' })
    );
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    link.click();
    setTimeout(() => URL.revokeObjectURL(url));
  }

  // ---------- Categories ----------
  async saveCategory(category: Omit<Category, 'id'> & { id?: number }): Promise<void> {
    const body = { categoryId: category.id ?? 0, categoryName: category.name, categoryDescription: category.description };
    await (category.id ? this.put('Categories', body) : this.post('Categories', body));
    await this.refresh();
  }

  categoryInUse(id: number): boolean {
    return this.opportunities().some(o => o.categoryId === id);
  }

  async deleteCategory(id: number): Promise<void> {
    await this.delete(`Categories/delete/${id}`);
    await this.refresh();
  }

  // ---------- Companies ----------
  async saveCompany(company: Omit<Company, 'id'> & { id?: number }): Promise<void> {
    const digits = company.phone.replace(/\D/g, '');
    const body = {
      companyid: company.id ?? 0, companyName: company.name, companyLocation: company.location,
      companyEmail: company.email.trim(), companyPhone: digits ? Number(digits) : null,
      companyWebsite: company.website.trim(), companyDescription: company.description.trim(),
      companyCreatedAt: company.id ? (this.companyCreatedAt.get(company.id) ?? null) : localNow()
    };
    await (company.id ? this.put('Company', body) : this.post('Company', body));
    await this.refresh();
  }

  companyInUse(id: number): boolean {
    return this.opportunities().some(o => o.companyId === id);
  }

  async deleteCompany(id: number): Promise<void> {
    await this.delete(`Company/delete/${id}`);
    await this.refresh();
  }

  // ---------- Opportunities ----------
  async saveOpportunity(opportunity: Omit<Opportunity, 'id' | 'type'> & { id?: number }): Promise<void> {
    let id = opportunity.id;
    if (id) {
      await this.put('Opportunity', toOpportunityDto(opportunity));
    } else {
      id = (await this.post<{ opportunityId: number }>('Opportunity', toOpportunityDto(opportunity))).opportunityId;
    }
    try {
      await this.put(`Opportunity/${id}/Skills`, opportunity.skills);
    } finally {
      await this.refresh();
    }
  }

  async setOpportunityStatus(id: number, status: OpportunityStatus): Promise<void> {
    const current = this.opportunities().find(o => o.id === id);
    if (!current) return;
    await this.put('Opportunity', toOpportunityDto({ ...current, status }));
    await this.refresh();
  }

  /** The API also removes the applications and skills of the opportunity. */
  async deleteOpportunity(id: number): Promise<void> {
    await this.delete(`Opportunity/delete/${id}`);
    await this.refresh();
  }

  // ---------- Applications ----------
  hasApplied(studentId: number, opportunityId: number): boolean {
    return this.applications().some(a => a.studentId === studentId && a.opportunityId === opportunityId);
  }

  /** The API takes the student from the token, not from the request. Returns the new application's id. */
  async addApplication(opportunityId: number, coverLetter: string): Promise<number> {
    const created = await this.post<ApplicationDto>('Applications', { opportunityId, coverLetter });
    await this.refresh();
    return created.applicationId;
  }

  async setApplicationStatus(id: number, status: ApplicationStatus): Promise<void> {
    const statusId = this.statuses.find(s => showStatus(s.statusName) === status)?.statusId;
    if (!statusId) throw new Error(`Status "${status}" is missing from the database.`);
    await this.put(`Applications/${id}/Status/${statusId}`, null);
    await this.refresh();
  }

  // ---------- Views ----------
  toView(o: Opportunity): OpportunityView {
    const company = this.companies().find(c => c.id === o.companyId);
    const category = this.categories().find(c => c.id === o.categoryId);
    const expired = isExpired(o.deadline);
    const name = company?.name || 'Unknown company';
    return {
      ...o,
      companyName: name,
      companyInitial: name.charAt(0).toUpperCase(),
      categoryName: category?.name ?? 'Uncategorized',
      colorClass: COLORS[o.companyId % COLORS.length],
      expired,
      open: o.status === 'Published' && !expired
    };
  }

  getOpportunityView(id: number): OpportunityView | undefined {
    const o = this.opportunities().find(x => x.id === id);
    return o ? this.toView(o) : undefined;
  }
}

function toOpportunityDto(o: Omit<Opportunity, 'id' | 'type'> & { id?: number }) {
  return {
    opportunityId: o.id ?? 0, opportunityTitle: o.title, opportunityDescription: o.description,
    opportunityLocation: o.location, opportunityDuration: o.duration, qualifications: o.qualifications.join('\n'),
    applicationDeadline: o.deadline || null, opportunityStatus: o.status, categoryId: o.categoryId,
    opportunityTypeId: o.typeId, companyid: o.companyId
  };
}

/** The database says "UnderReview"; the pages say "Under Review". */
function showStatus(name: string): ApplicationStatus {
  return name.replace(/([a-z])([A-Z])/g, '$1 $2') as ApplicationStatus;
}

/** COMPANY_PHONE is a NUMBER, which drops the leading zero of local numbers. */
function showPhone(phone: number | null): string {
  if (phone === null) return '';
  const digits = String(phone);
  return digits.length === 8 || digits.length === 9 ? '0' + digits : digits;
}

/** CVs are stored as "<random id>__<original name>". */
function cvDisplayName(path: string | null | undefined): string {
  const name = (path ?? '').split(/[\\/]/).pop()!;
  const split = name.indexOf('__');
  return split < 0 ? name : name.slice(split + 2);
}

export function describeExperiences(experiences: Experience[]): string {
  return experiences
    .map(e => {
      const years = [e.startDate.slice(0, 4), e.endDate.slice(0, 4)].filter(Boolean).join(' - ');
      return e.title + (e.organization ? ` at ${e.organization}` : '') + (years ? ` (${years})` : '');
    })
    .join('; ');
}

/** Local time without a zone, the way the API stores dates. */
function localNow(): string {
  const now = new Date();
  return new Date(now.getTime() - now.getTimezoneOffset() * 60000).toISOString().slice(0, 19);
}

/** A deadline is expired once its whole day has passed. */
export function isExpired(deadline: string): boolean {
  const end = new Date(deadline + 'T23:59:59');
  return end.getTime() < Date.now();
}
