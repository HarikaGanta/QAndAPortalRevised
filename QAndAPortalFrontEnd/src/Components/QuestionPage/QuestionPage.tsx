import { useGetQuestionsQuery } from '../../Store/Slices/apiSlice';
import { useAppSelector } from '../../hooks';
import { type RootState } from '../../Store/Store';
import { QuestionItem } from '../HomePage/QuestionItem';

export default function QuestionsPage() {
  // Check if user is logged in
  const isLoggedIn = useAppSelector((state: RootState) => state.user.isLoggedIn);

  // Fetch all questions
  const { data: questions, isLoading: questionsLoading, error: questionsError } = useGetQuestionsQuery();

  if (questionsLoading) return <div>Loading questions...</div>;
  if (questionsError) return <div>Error loading questions</div>;
  if (!questions || questions.length === 0) return <div>No questions found</div>;

  return (
    <div className="questions-page">
      <h1>All Questions</h1>
      <ul>
        {questions.map((q) => (
          <QuestionItem key={q.id} question={q} showAnswers={isLoggedIn} />
        ))}
      </ul>
    </div>
  );
}
