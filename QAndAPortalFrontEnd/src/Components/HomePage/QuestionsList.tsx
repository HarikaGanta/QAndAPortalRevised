import { QuestionItem } from './QuestionItem';

interface QuestionListProps {
  questions: any[];
  showAnswers: boolean;
  isLoading: boolean;
}

export default function QuestionList({
  questions,
  showAnswers,
  isLoading,
}: QuestionListProps) {
  if (isLoading) return null;

  if (!questions || questions.length === 0) {
    return <div>No questions found.</div>;
  }

  return (
    <ul className="question-list">
      {questions.map(q => (
        <QuestionItem key={q.id} question={q} showAnswers={showAnswers} />
      ))}
    </ul>
  );
}
