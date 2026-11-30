/** Acesso seguro ao storage (pode estar indisponível em modo privado ou WebViews restritas). */
export class BrowserStorage {
  constructor(private readonly storage: () => Storage) {}

  get(key: string): string | null {
    try {
      return this.storage().getItem(key);
    } catch {
      return null;
    }
  }

  set(key: string, value: string): void {
    try {
      this.storage().setItem(key, value);
    } catch {
      /* armazenamento indisponível: o estado fica apenas em memória */
    }
  }

  remove(key: string): void {
    try {
      this.storage().removeItem(key);
    } catch {
      /* ignorado */
    }
  }
}
