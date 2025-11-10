import { type QuestionDto, type AnswerDto, Status, UserRole } from '../../Types/Dto';
import { useGetAnswersByQuestionQuery } from '../../Store/Slices/apiSlice';
import { useAppSelector } from '../../hooks';
import type { RootState } from '../../Store/Store';
import { AnswerBox } from './Answer';

interface QuestionItemProps {
  question: QuestionDto;
  showAnswers: boolean;
}

export function QuestionItem({ question, showAnswers }: QuestionItemProps) {
  const { isLoggedIn, currentUser } = useAppSelector((state: RootState) => state.user);

  const { data: answers, isLoading: answersLoading } = useGetAnswersByQuestionQuery(
    question.id,
    { skip: !showAnswers }
  );

  
  const canAnswer = isLoggedIn && (currentUser?.privilege == Status.Approved || currentUser?.role == UserRole.Admin) ;

  // useEffect(()=>{
  //   console.log(isLoggedIn);
  //   console.log(currentUser?.privilege == Status.Approved);
  //   console.log(currentUser?.role == UserRole.Admin);
  // },[canAnswer])

  return (
    <li style={{ border: '1px solid #ccc', padding: '1rem', marginBottom: '1rem' }}>
      <h2>{question.que}</h2>
      <p>
        <strong>Asked by:</strong> User {question.userId}
      </p>

      {showAnswers ? (
        <>
          <h3>Answers:</h3>
          {answersLoading ? (
            <div>Loading answers...</div>
          ) : answers && answers.length > 0 ? (
            <ul>
              {answers.map((a: AnswerDto) => (
                <li key={a.id}>
                  <strong>User {a.userId}:</strong> {a.ans}
                </li>
              ))}
            </ul>
          ) : (
            <div>No answers yet.</div>
          )}

          {/* ✅ Only privileged users see the answer box */}
          {canAnswer && <AnswerBox questionId={question.id} />}
        </>
      ) : (
        <p style={{ fontStyle: 'italic' }}>Login to view answers</p>
      )}
    </li>
  );
}
