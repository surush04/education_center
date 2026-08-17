import { Injectable, signal } from '@angular/core';
import { PaymentMethod, PaymentStatus } from '../models/finance.models';
import { Lang, TRANSLATIONS } from '../i18n/translations';

const LANG_KEY = 'ec_lang';

@Injectable({ providedIn: 'root' })
export class I18nService {
  readonly lang = signal<Lang>(this.loadLang());

  t(key: string): string {
    const entry = TRANSLATIONS[key];
    if (!entry) return key;
    return entry[this.lang()] ?? entry.tg;
  }

  setLang(lang: Lang): void {
    this.lang.set(lang);
    localStorage.setItem(LANG_KEY, lang);
  }

  paymentStatus(status: PaymentStatus): string {
    const keys: Record<PaymentStatus, string> = {
      [PaymentStatus.Unpaid]: 'payment.status.unpaid',
      [PaymentStatus.PartiallyPaid]: 'payment.status.partial',
      [PaymentStatus.Paid]: 'payment.status.paid',
      [PaymentStatus.Overdue]: 'payment.status.overdue'
    };
    return this.t(keys[status]);
  }

  paymentMethod(method: PaymentMethod): string {
    const keys: Record<PaymentMethod, string> = {
      [PaymentMethod.Cash]: 'payment.method.cash',
      [PaymentMethod.Card]: 'payment.method.card',
      [PaymentMethod.BankTransfer]: 'payment.method.transfer',
      [PaymentMethod.Other]: 'payment.method.other'
    };
    return this.t(keys[method]);
  }

  private loadLang(): Lang {
    const saved = localStorage.getItem(LANG_KEY) as Lang | null;
    return saved === 'tg' || saved === 'ru' || saved === 'en' ? saved : 'tg';
  }
}
