import { useGetQuestionsQuery } from '../../Store/Slices/apiSlice';
import { useAppSelector } from '../../hooks';
import type { RootState } from '../../Store/Store';
import HeaderBar from './HeaderBar';
import QuestionList from './QuestionsList';
import './HomePage.css';

export default function HomePage() {
  const { isLoggedIn } = useAppSelector((state: RootState) => state.user);
  const { data: questions, isLoading, error } = useGetQuestionsQuery();

  // Guests see questions without answers
  const filteredQuestions = !isLoggedIn
    ? (questions ?? []).map(q => ({ ...q, answers: [] }))
    : questions ?? [];

  return (
    <div className="home-page">
      <HeaderBar />
      <main className="questions-container">
        {isLoading && <div className="loading">Loading questions...</div>}
        {error && <div className="error">Error loading questions.</div>}
        <QuestionList
          questions={filteredQuestions}
          showAnswers={isLoggedIn}
          isLoading={isLoading}
        />
      </main>
    </div>
  );
}
