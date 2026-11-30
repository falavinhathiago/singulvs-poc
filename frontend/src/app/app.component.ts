import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { PlatformService } from './core/platform.service';
import { Platform } from './singulvs/models/singulvs.models';
import { SingulvsWidgetComponent } from './singulvs/components/singulvs-widget/singulvs-widget.component';
import { WidgetStateStore } from './singulvs/state/widget-state.store';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, SingulvsWidgetComponent],
  templateUrl: './app.component.html',
  host: { '[attr.data-platform]': 'platform.current()' }
})
export class AppComponent {
  protected readonly platform = inject(PlatformService);
  protected readonly assistant = inject(WidgetStateStore);

  protected readonly menu = [
    { path: '/', label: 'Início', exact: true },
    { path: '/pedidos', label: 'Pedidos', exact: false },
    { path: '/estoque', label: 'Estoque', exact: false },
    { path: '/producao', label: 'Produção', exact: false }
  ];

  skipToContent(event: Event): void {
    event.preventDefault();
    document.getElementById('conteudo')?.focus();
  }

  onPlatformChange(value: string): void {
    this.platform.select(value as Platform);
  }
}
