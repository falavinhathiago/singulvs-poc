import { Injectable, NgZone, inject, signal } from '@angular/core';

/* A Web Speech API ainda não possui tipagem oficial no TypeScript. */
// eslint-disable-next-line @typescript-eslint/no-explicit-any
type SpeechRecognitionLike = any;

/**
 * Captura de fala (SpeechRecognition) e leitura das respostas (SpeechSynthesis) no navegador.
 * Suporte varia: Chrome/Edge completos; Safari parcial; Firefox sem reconhecimento.
 */
@Injectable({ providedIn: 'root' })
export class SpeechService {
  private readonly zone = inject(NgZone);
  private readonly recognitionCtor: SpeechRecognitionLike =
    (globalThis as SpeechRecognitionLike).SpeechRecognition ?? (globalThis as SpeechRecognitionLike).webkitSpeechRecognition;
  private recognition: SpeechRecognitionLike | null = null;

  readonly recognitionSupported = !!this.recognitionCtor;
  readonly synthesisSupported = 'speechSynthesis' in globalThis;
  readonly listening = signal(false);
  readonly interimTranscript = signal('');
  readonly error = signal<string | null>(null);

  listen(onFinalResult: (text: string) => void): void {
    if (!this.recognitionSupported || this.listening()) {
      return;
    }

    this.error.set(null);
    this.recognition = new this.recognitionCtor();
    this.recognition.lang = 'pt-BR';
    this.recognition.interimResults = true;
    this.recognition.continuous = false;

    this.recognition.onresult = (event: SpeechRecognitionLike) => this.zone.run(() => {
      const result = event.results[event.results.length - 1];
      const transcript: string = result[0].transcript;
      if (result.isFinal) {
        this.interimTranscript.set('');
        onFinalResult(transcript.trim());
      } else {
        this.interimTranscript.set(transcript);
      }
    });
    this.recognition.onerror = (event: SpeechRecognitionLike) =>
      this.zone.run(() => this.error.set(this.describeError(event.error)));
    this.recognition.onend = () => this.zone.run(() => {
      this.listening.set(false);
      this.interimTranscript.set('');
    });

    this.recognition.start();
    this.listening.set(true);
  }

  stop(): void {
    this.recognition?.stop();
  }

  speak(text: string): void {
    if (!this.synthesisSupported) {
      return;
    }
    speechSynthesis.cancel();
    const utterance = new SpeechSynthesisUtterance(text);
    utterance.lang = 'pt-BR';
    speechSynthesis.speak(utterance);
  }

  stopSpeaking(): void {
    if (this.synthesisSupported) {
      speechSynthesis.cancel();
    }
  }

  private describeError(code: string): string {
    switch (code) {
      case 'not-allowed':
      case 'service-not-allowed':
        return 'Permissão de microfone negada.';
      case 'no-speech':
        return 'Nenhuma fala detectada.';
      case 'network':
        return 'Falha de rede no reconhecimento de voz.';
      default:
        return 'Não foi possível capturar a fala.';
    }
  }
}
