import React, { useState } from 'react';
import { useCreateQuestionMutation } from '../Store/Slices/apiSlice';
import { type CreateQuestionDto, type UserDto, Status } from '../Types/Dto';
import { useAppSelector } from '../hooks';
import type { RootState } from  '../Store/Store';


const PostQuestion: React.FC = () => {
    const {currentUser}=useAppSelector((state:RootState)=>state.user);
  const [questionText, setQuestionText] = useState('');
  const [createQuestion, { isLoading, error }] = useCreateQuestionMutation();

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    if (!currentUser) return alert('Please log in to post a question.');

    if (currentUser.privilege !== Status.Approved) {
      return alert('You do not have the privilege to post a question.');
    }

    const payload: CreateQuestionDto = {
      userId: currentUser.userId,
      que: questionText,
    };

    try {
      await createQuestion(payload).unwrap();
      setQuestionText('');
      alert('Question posted successfully!');
    } catch (err) {
      console.error(err);
      alert('Failed to post question.');
    }
  };

  return (
    <div style={{ maxWidth: '600px', margin: '1rem auto', padding: '1rem', border: '1px solid #ddd', borderRadius: '8px', background: '#fafafa' }}>
      <h2>Post a Question</h2>
      {!currentUser && <p style={{ color: 'red' }}>You must log in to post a question.</p>}
      {currentUser && currentUser.privilege !== Status.Approved && (
        <p style={{ color: 'red' }}>You do not have the privilege to post questions. Please wait for admin approval.</p>
      )}

      <form onSubmit={handleSubmit}>
        <textarea
          placeholder="Type your question here..."
          value={questionText}
          onChange={(e) => setQuestionText(e.target.value)}
          rows={4}
          style={{ width: '100%', padding: '0.5rem', marginBottom: '0.5rem', borderRadius: '6px', border: '1px solid #ccc' }}
          disabled={!currentUser || currentUser.privilege !== Status.Approved}
          required
        />
        <button
          type="submit"
          style={{
            padding: '0.5rem 1rem',
            background: '#4caf50',
            color: 'white',
            border: 'none',
            borderRadius: '6px',
            cursor: currentUser && currentUser.privilege === Status.Approved ? 'pointer' : 'not-allowed',
          }}
          disabled={!currentUser || currentUser.privilege !== Status.Approved || isLoading}
        >
          {isLoading ? 'Posting...' : 'Post Question'}
        </button>
      </form>

      {error && <p style={{ color: 'red', marginTop: '0.5rem' }}>Error posting question.</p>}
    </div>
  );
};

export default PostQuestion;
