import { CommonModule } from '@angular/common';
import { Component, inject, Input } from '@angular/core';
import { Lang } from '../../i18n/translations';
import { I18nService } from '../../services/i18n.service';
import { TranslatePipe } from '../../pipes/translate.pipe';

@Component({
  selector: 'app-language-switcher',
  standalone: true,
  imports: [CommonModule, TranslatePipe],
  template: `
    <div class="lang-switch"
      [class.sidebar]="variant === 'sidebar'"
      [class.sidebar-dark]="variant === 'sidebar-dark'">
      @for (code of langs; track code) {
        <button type="button"
          [class.active]="i18n.lang() === code"
          (click)="pick(code)">{{ 'lang.' + code | t }}</button>
      }
    </div>
  `,
  styles: [`
    .lang-switch {
      display: flex;
      gap: 0.1rem;
      background: var(--ec-surface-2, #f1f5f9);
      border-radius: 6px;
      padding: 0.1rem;
      border: 1px solid var(--ec-border-soft, #eef1f6);
    }
    button {
      border: none;
      background: transparent;
      color: var(--ec-muted, #64748b);
      font-size: 0.6rem;
      font-weight: 700;
      padding: 0.18rem 0.32rem;
      border-radius: 4px;
      cursor: pointer;
      letter-spacing: 0.03em;
    }
    button.active {
      background: var(--ec-surface, #fff);
      color: var(--ec-primary-dark, #4848b8);
      box-shadow: 0 1px 2px rgba(20, 27, 45, 0.08);
    }
    .lang-switch.sidebar,
    .lang-switch.sidebar-dark {
      width: 100%;
    }
    .lang-switch.sidebar button,
    .lang-switch.sidebar-dark button {
      flex: 1;
    }
    .lang-switch.sidebar-dark {
      background: rgba(255, 255, 255, 0.05);
      border-color: rgba(255, 255, 255, 0.08);
    }
    .lang-switch.sidebar-dark button {
      color: rgba(203, 213, 225, 0.75);
    }
    .lang-switch.sidebar-dark button.active {
      background: rgba(99, 102, 241, 0.35);
      color: #e0e7ff;
      box-shadow: none;
    }
  `]
})
export class LanguageSwitcherComponent {
  readonly i18n = inject(I18nService);
  readonly langs: Lang[] = ['tg', 'ru', 'en'];
  @Input() variant: 'default' | 'sidebar' | 'sidebar-dark' = 'default';

  pick(code: Lang): void {
    this.i18n.setLang(code);
  }
}
