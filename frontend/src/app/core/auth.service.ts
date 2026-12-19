import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject } from '@angular/core';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { API_URL } from './api.config';
import { apiError } from './api-error';
import { Experience, Role, User } from './models';
import { SessionService } from './session.service';
import { StoreService, describeExperiences } from './store.service';

export interface RegisterData {
  fullName: string;
  email: string;
  phone: string;
  institution: string;
  major: string;
  password: string;
}

export interface ProfileData {
  fullName: string;
  email: string;
  phone: string;
  institution: string;
  major: string;
  skills: string[];
  experiences: Experience[];
}

/** GET/PUT api/StudentProfiles/Me */
interface AccountDto {
  userId: number;
  fullName: string;
  email: string;
  phone: string;
  university: string;
  major: string;
  cvFileName: string;
  skills: string[];
  experiences: { title: string; organization: string | null; startDate: string | null; endDate: string | null }[];
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private session = inject(SessionService);
  private store = inject(StoreService);
  private router = inject(Router);

  readonly user = this.session.user.asReadonly();
  readonly isLoggedIn = computed(() => this.user() !== null);
  readonly isAdmin = computed(() => this.user()?.role === 'Admin');
  readonly isStudent = computed(() => this.user()?.role === 'Student');

  /** Runs once before the first page: restores the session, then loads the data. */
  async init(): Promise<void> {
    if (this.session.token()) {
      try {
        await this.loadUser();
      } catch {
        /* an expired token was already cleared by the interceptor */
      }
    }
    await this.store.refresh();
  }

  async login(
    email: string,
    password: string
  ): Promise<{ ok: true; role: Role } | { ok: false; error: string }> {
    try {
      const result = await firstValueFrom(
        this.http.post<{ token: string }>(`${API_URL}/Users/Login`, {
          userEmail: email.trim(),
          userPassword: password
        })
      );
      this.session.start(result.token);
      const user = await this.loadUser();
      await this.store.refresh();
      return { ok: true, role: user.role };
    } catch (error) {
      this.session.clear();
      return { ok: false, error: apiError(error) };
    }
  }

  async register(data: RegisterData): Promise<{ ok: true } | { ok: false; error: string }> {
    const { institution, ...rest } = data;
    try {
      await firstValueFrom(this.http.post(`${API_URL}/Users/Register`, { ...rest, university: institution }));
      return { ok: true };
    } catch (error) {
      return { ok: false, error: apiError(error) };
    }
  }

  async updateProfile(data: ProfileData): Promise<void> {
    const { institution, ...rest } = data;
    const account = await firstValueFrom(
      this.http.put<AccountDto>(`${API_URL}/StudentProfiles/Me`, {
        ...rest,
        university: institution,
        experiences: data.experiences.map(e => ({
          title: e.title,
          organization: e.organization || null,
          startDate: e.startDate || null,
          endDate: e.endDate || null
        }))
      })
    );
    this.session.user.set(toStudent(account));
  }

  async uploadCv(file: File): Promise<void> {
    const body = new FormData();
    body.append('file', file);
    const result = await firstValueFrom(
      this.http.post<{ cvFileName: string }>(`${API_URL}/StudentProfiles/Me/Cv`, body)
    );
    this.session.user.update(u => (u ? { ...u, cvFileName: result.cvFileName } : u));
  }

  logout() {
    this.session.clear();
    this.store.clearPrivate();
    this.router.navigateByUrl('/');
  }

  homeFor(role: Role): string {
    return role === 'Admin' ? '/admin' : '/opportunities';
  }

  private async loadUser(): Promise<User> {
    const me = await firstValueFrom(
      this.http.get<{ userId: number; userEmail: string; userFullName: string; userPhone: string; userRole: Role }>(
        `${API_URL}/Users/Me`
      )
    );
    const user: User =
      me.userRole === 'Admin'
        ? {
            id: me.userId, role: 'Admin', fullName: me.userFullName ?? '', email: me.userEmail,
            phone: me.userPhone ?? '', institution: '', major: '', skills: '', experience: '',
            experiences: [], cvFileName: ''
          }
        : toStudent(await firstValueFrom(this.http.get<AccountDto>(`${API_URL}/StudentProfiles/Me`)));
    this.session.user.set(user);
    return user;
  }
}

function toStudent(a: AccountDto): User {
  const experiences: Experience[] = a.experiences.map(e => ({
    title: e.title,
    organization: e.organization ?? '',
    startDate: e.startDate?.slice(0, 10) ?? '',
    endDate: e.endDate?.slice(0, 10) ?? ''
  }));
  return {
    id: a.userId, role: 'Student', fullName: a.fullName, email: a.email, phone: a.phone,
    institution: a.university, major: a.major, skills: a.skills.join(', '),
    experience: describeExperiences(experiences), experiences, cvFileName: a.cvFileName
  };
}
