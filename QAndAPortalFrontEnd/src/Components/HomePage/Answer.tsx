import { useState } from 'react';
import { useCreateAnswerMutation } from '../../Store/Slices/apiSlice';
import { useAppDispatch, useAppSelector } from '../../hooks';
// import type { RootState } from '@reduxjs/toolkit/query';
import type { RootState } from '../../Store/Store'; // Adjust the path as needed to your store file

interface AnswerBoxProps {
  questionId: number;
}

export function AnswerBox({ questionId }: AnswerBoxProps) {
  const [text, setText] = useState('');
  //qid,userid,ans
  const [createAnswer]=useCreateAnswerMutation();
//   const { isLoggedIn, currentUser } = useAppSelector((state: RootState) => state.user);
  const {currentUser } = useAppSelector((state: RootState) => state.user);
  const userId:number=currentUser?.userId || 1;
  const handlePost = () => {
    if (!text.trim()) return;
    createAnswer({ questionId, userId, ans: text });
    console.log(`Posting answer for question ${questionId}:`, text);
    setText('');
  };

  return (
    <div style={{ marginTop: '1rem' }}>
      <textarea
        value={text}
        onChange={(e) => setText(e.target.value)}
        placeholder="Write your answer..."
        style={{ width: '100%', minHeight: '60px' }}
      />
      <button onClick={handlePost} style={{ marginTop: '0.5rem' }}>
        Post Answer
      </button>
    </div>
  );
}
