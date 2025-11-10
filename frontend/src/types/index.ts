export interface User {
  id: string;
  email: string;
  displayName: string;
  reputation: number;
  createdAt: string;
}

export interface UserProfile extends User {
  questionCount: number;
  answerCount: number;
  recentQuestions: QuestionSummary[];
  recentAnswers: AnswerSummary[];
}

export interface Tag {
  id: string;
  name: string;
  count: number;
}

export interface QuestionSummary {
  id: string;
  title: string;
  body: string;
  author: User;
  createdAt: string;
  updatedAt?: string;
  votes: number;
  viewCount: number;
  answerCount: number;
  tags: Tag[];
}

export interface QuestionDetail extends QuestionSummary {
  answers: Answer[];
}

export interface Answer {
  id: string;
  questionId: string;
  body: string;
  author: User;
  createdAt: string;
  updatedAt?: string;
  votes: number;
  isAccepted: boolean;
}

export interface AnswerSummary {
  id: string;
  body: string;
  questionId: string;
  questionTitle: string;
  createdAt: string;
  votes: number;
  isAccepted: boolean;
}

export interface CreateQuestionDto {
  title: string;
  body: string;
  tags: string[];
}

export interface CreateAnswerDto {
  body: string;
}

export interface QuestionListResponse {
  questions: QuestionSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface VoteDto {
  voteType: number; // 1 for upvote, -1 for downvote
}

export interface VoteResultDto {
  totalVotes: number;
  message: string;
}

export interface MockLoginRequest {
  email: string;
  displayName?: string;
}

export interface AuthResponse {
  token: string;
  user: User;
  expiresIn: number;
}
