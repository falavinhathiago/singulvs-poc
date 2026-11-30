import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink],
  template: `
    <h1>Bem-vindo</h1>
    <p>Esta tela simula a plataforma hospedeira. O assistente <strong>Singulvs</strong> fica disponível no canto inferior direito
      (ou com <kbd>Alt</kbd>+<kbd>S</kbd>) e pode ser aberto, minimizado, expandido ou ocultado sem interromper a operação.</p>

    <section class="cards">
      <a class="card" routerLink="/pedidos"><h2>Pedidos</h2><p>Cadastre um pedido enquanto conversa com o assistente.</p></a>
      <a class="card" routerLink="/estoque"><h2>Estoque</h2><p>Consulte saldos de produtos.</p></a>
      <a class="card" routerLink="/producao"><h2>Produção</h2><p>Acompanhe as ordens de produção.</p></a>
    </section>

    <section class="tips">
      <h2>Roteiro sugerido para testar a POC</h2>
      <ol>
        <li>Abra o assistente e pergunte <em>"Qual o faturamento por mês?"</em>.</li>
        <li>Clique em <em>"Ordenar do maior para o menor"</em> (o assistente usa o contexto da tabela anterior).</li>
        <li>Baixe a planilha clicando em <strong>Excel</strong>.</li>
        <li>Minimize, navegue até <strong>Pedidos</strong>, cadastre um pedido e volte ao assistente: a conversa continua lá.</li>
        <li>Recarregue a página (F5): o histórico é restaurado.</li>
        <li>Use o microfone (Chrome/Edge) e o botão <strong>Ouvir</strong> para voz.</li>
      </ol>
    </section>
  `
})
export class HomeComponent {}
