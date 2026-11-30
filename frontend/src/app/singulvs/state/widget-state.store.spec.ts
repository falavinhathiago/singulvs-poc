import { TestBed } from '@angular/core/testing';
import { WidgetStateStore } from './widget-state.store';

describe('WidgetStateStore', () => {
  let store: WidgetStateStore;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({});
    store = TestBed.inject(WidgetStateStore);
  });

  it('inicia fechado', () => {
    expect(store.state()).toBe('closed');
  });

  it('alterna entre aberto e minimizado', () => {
    store.toggle();
    expect(store.state()).toBe('open');
    store.toggle();
    expect(store.state()).toBe('minimized');
  });

  it('alterna expansão', () => {
    store.open();
    store.toggleExpand();
    expect(store.state()).toBe('expanded');
    store.toggleExpand();
    expect(store.state()).toBe('open');
  });

  it('conta respostas não lidas apenas quando o painel não está visível', () => {
    store.minimize();
    store.notifyAssistantMessage();
    store.notifyAssistantMessage();
    expect(store.unread()).toBe(2);

    store.open();
    expect(store.unread()).toBe(0);
    store.notifyAssistantMessage();
    expect(store.unread()).toBe(0);
  });

  it('persiste o estado na sessão', () => {
    store.hide();
    expect(sessionStorage.getItem('singulvs.widget-state')).toBe('hidden');
  });
});
