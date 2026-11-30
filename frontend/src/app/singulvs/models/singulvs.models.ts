export type Platform = 'MinhasOperacoes' | 'ModaIndustrial' | 'ColetorModa';
export type MessageRole = 'User' | 'Assistant';
export type InputMode = 'Text' | 'Voice';
export type ConversationStatus = 'Active' | 'Archived';

export interface TableData {
  title: string;
  columns: string[];
  rows: string[][];
}

export interface ChatMessage {
  id: string;
  role: MessageRole;
  text: string;
  inputMode: InputMode;
  table: TableData | null;
  suggestions: string[];
  createdAt: string;
  pending?: boolean;
}

export interface Conversation {
  id: string;
  title: string;
  platform: Platform;
  status: ConversationStatus;
  createdAt: string;
  updatedAt: string;
  messages: ChatMessage[];
}

export interface SendMessageResult {
  userMessage: ChatMessage;
  assistantMessage: ChatMessage;
}

/** Estados visuais do widget: a conversa nunca bloqueia a operação do sistema hospedeiro. */
export type WidgetState = 'closed' | 'open' | 'expanded' | 'minimized' | 'hidden';
