import { Directive, Input, TemplateRef, ViewContainerRef, inject } from '@angular/core';
import { PermissionService } from '../services/permission.service';

@Directive({
  selector: '[appHasPermission]',
  standalone: true
})
export class HasPermissionDirective {
  private readonly templateRef = inject(TemplateRef<unknown>);
  private readonly viewContainer = inject(ViewContainerRef);
  private readonly permissions = inject(PermissionService);
  private requireAll = false;

  @Input()
  set appHasPermission(value: string | string[]) {
    this.updateView(value);
  }

  @Input()
  set appHasPermissionMode(mode: 'any' | 'all') {
    this.requireAll = mode === 'all';
  }

  private updateView(value: string | string[]): void {
    const keys = (Array.isArray(value) ? value : [value]).filter(Boolean);
    const allowed = keys.length === 0
      ? true
      : this.requireAll
        ? keys.every(k => this.permissions.has(k))
        : keys.some(k => this.permissions.has(k));

    this.viewContainer.clear();
    if (allowed) {
      this.viewContainer.createEmbeddedView(this.templateRef);
    }
  }
}
