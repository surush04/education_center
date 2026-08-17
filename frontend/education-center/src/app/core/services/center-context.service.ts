import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { LearningCenter } from '../models/owner.models';

const CENTER_ID_KEY = 'ec_active_center_id';
const CENTER_NAME_KEY = 'ec_active_center_name';

@Injectable({ providedIn: 'root' })
export class CenterContextService {
  private readonly subject = new BehaviorSubject<{ id: string; name: string } | null>(this.load());

  activeCenter$ = this.subject.asObservable();

  get activeCenter(): { id: string; name: string } | null {
    return this.subject.value;
  }

  get hasActiveCenter(): boolean {
    return !!this.activeCenter?.id;
  }

  enterCenter(center: Pick<LearningCenter, 'id' | 'name'>): void {
    sessionStorage.setItem(CENTER_ID_KEY, center.id);
    sessionStorage.setItem(CENTER_NAME_KEY, center.name);
    this.subject.next({ id: center.id, name: center.name });
  }

  leaveCenter(): void {
    sessionStorage.removeItem(CENTER_ID_KEY);
    sessionStorage.removeItem(CENTER_NAME_KEY);
    this.subject.next(null);
  }

  private load(): { id: string; name: string } | null {
    const id = sessionStorage.getItem(CENTER_ID_KEY);
    const name = sessionStorage.getItem(CENTER_NAME_KEY);
    return id && name ? { id, name } : null;
  }
}
