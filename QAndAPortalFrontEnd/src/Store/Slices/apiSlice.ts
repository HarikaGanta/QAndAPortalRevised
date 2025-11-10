import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';
import type {
  UserDto,
  CreateUserDto,
  UpdateUserDto,
  LoginDto,
  QuestionDto,
  CreateQuestionDto,
  UpdateQuestionDto,
  AnswerDto,
  CreateAnswerDto,
  UpdateAnswerDto,
  ApiResponseDto,
} from '../../Types/Dto';

export const apiSlice = createApi({
  reducerPath: 'api',
  baseQuery: fetchBaseQuery({
    baseUrl: 'http://localhost:5080/',
    prepareHeaders: (headers) => {
      const token = localStorage.getItem('token');
      if (token) headers.set('Authorization', `Bearer ${token}`);
      return headers;
    },
  }),
  tagTypes: ['User', 'Question', 'Answer'],

  endpoints: (builder) => ({
    // ===== AUTH =====
    login: builder.mutation<ApiResponseDto, LoginDto>({
      query: (credentials) => ({
        url: 'login',
        method: 'POST',
        body: credentials,
      }),
      invalidatesTags: [{ type: 'User', id: 'LIST' }],
    }),

    // ===== USER CRUD & ACTIONS =====
    getUsers: builder.query<UserDto[], void>({
      query: () => 'User',
      providesTags: (result) =>
        result
          ? [
            ...result.map((u) => ({ type: 'User' as const, id: u.userId })),
            { type: 'User' as const, id: 'LIST' },
          ]
          : [{ type: 'User' as const, id: 'LIST' }],
    }),

    createUser: builder.mutation<UserDto, CreateUserDto>({
      query: (body) => ({ url: 'User', method: 'POST', body }),
      invalidatesTags: [{ type: 'User', id: 'LIST' }],
    }),

    getUserById: builder.query<UserDto, number>({
      query: (userId) => `User/${userId}`,
      providesTags: (result, error, id) => [{ type: 'User', id }],
    }),

    pendingAdminRequests: builder.query<UserDto[], void>({
      query: () => 'User/pending-or-approved-admin-request',
      providesTags: [{ type: 'User', id: 'LIST' }],
    }),

    pendingPrivilegeRequests: builder.query<UserDto[], void>({
      query: () => 'User/pending-or-approved-privilege-request',
      providesTags: [{ type: 'User', id: 'LIST' }],
    }),

    updateUser: builder.mutation<UserDto, { userId: number; data: UpdateUserDto }>({
      query: ({ userId, data }) => ({
        url: `User/${userId}`,
        method: 'PATCH',
        body: data,
      }),
      invalidatesTags: (r, e, { userId }) => [{ type: 'User', id: userId }],
    }),

    deleteUser: builder.mutation<void, number>({
      query: (userId) => ({ url: `User/${userId}`, method: 'DELETE' }),
      invalidatesTags: [{ type: 'User', id: 'LIST' }],
    }),

    // Admin / privilege operations
    requestAdmin: builder.mutation<void, number>({
      query: (userId) => ({ url: `User/${userId}/admin-requested`, method: 'PATCH' }),
      invalidatesTags: (r, e, userId) => [{ type: 'User', id: userId }],
    }),
    approveAdmin: builder.mutation<void, number>({
      query: (userId) => ({ url: `User/${userId}/admin-approved`, method: 'PATCH' }),
      invalidatesTags: [{ type: 'User', id: 'LIST' }], // <- invalidate LIST
    }),
    rejectAdmin: builder.mutation<void, number>({
      query: (userId) => ({ url: `User/${userId}/admin-rejected`, method: 'PATCH' }),
      invalidatesTags: [{ type: 'User', id: 'LIST' }], // <- invalidate LIST
    }),
    revokeAdmin: builder.mutation<void, number>({
      query: (userId) => ({ url: `User/${userId}/admin-revoked`, method: 'PATCH' }),
      invalidatesTags: [{ type: 'User', id: 'LIST' }], // <- invalidate LIST
    }),

    requestPrivilege: builder.mutation<void, number>({
      query: (userId) => ({ url: `User/${userId}/privilege-requested`, method: 'PATCH' }),
      invalidatesTags: (r, e, userId) => [{ type: 'User', id: userId }],
    }),
    approvePrivilege: builder.mutation<void, number>({
      query: (userId) => ({ url: `User/${userId}/privilege-approved`, method: 'PATCH' }),
      invalidatesTags: (r, e, userId) => [{ type: 'User', id: 'LIST' }],
    }),
    revokePrivilege: builder.mutation<void, number>({
      query: (userId) => ({ url: `User/${userId}/privilege-revoked`, method: 'PATCH' }),
      invalidatesTags: (r, e, userId) => [{ type: 'User', id: 'LIST' }],
    }),
    rejectPrivilege: builder.mutation<void, number>({
      query: (userId) => ({ url: `User/${userId}/privilege-rejected`, method: 'PATCH' }),
      invalidatesTags: (r, e, userId) => [{ type: 'User', id: 'LIST' }],
    }),

    // ===== QUESTION =====
    getQuestions: builder.query<QuestionDto[], void>({
      query: () => 'Question',
      providesTags: (result) =>
        result
          ? [
            ...result.map((q) => ({ type: 'Question' as const, id: q.id })),
            { type: 'Question', id: 'LIST' },
          ]
          : [{ type: 'Question', id: 'LIST' }],
    }),

    createQuestion: builder.mutation<QuestionDto, CreateQuestionDto>({
      query: (body) => ({ url: 'Question', method: 'POST', body }),
      invalidatesTags: [{ type: 'Question', id: 'LIST' }],
    }),

    updateQuestion: builder.mutation<QuestionDto, { id: number; data: UpdateQuestionDto }>({
      query: ({ id, data }) => ({
        url: `Question/${id}`,
        method: 'PATCH',
        body: data,
      }),
      invalidatesTags: (r, e, { id }) => [{ type: 'Question', id }],
    }),

    getQuestionById: builder.query<QuestionDto, number>({
      query: (id) => `Question/${id}`,
      providesTags: (r, e, id) => [{ type: 'Question', id }],
    }),

    deleteQuestion: builder.mutation<void, number>({
      query: (id) => ({ url: `Question/${id}`, method: 'DELETE' }),
      invalidatesTags: [{ type: 'Question', id: 'LIST' }],
    }),

    endQuestionThread: builder.mutation<void, number>({
      query: (questionId) => ({
        url: `Question/endQuestionThread/${questionId}`,
        method: 'PATCH',
      }),
      invalidatesTags: (r, e, questionId) => [
        { type: 'Question', id: questionId },
        { type: 'Question', id: 'LIST' },
      ],
    }),

    // ===== ANSWER =====
    getAnswersByQuestion: builder.query<AnswerDto[], number>({
      query: (questionId) => `Answer/${questionId}`,
      providesTags: (result, error, questionId) =>
        result
          ? [
            ...result.map((a) => ({ type: 'Answer' as const, id: a.id })),
            { type: 'Answer', id: `Q-${questionId}` },
          ]
          : [{ type: 'Answer', id: `Q-${questionId}` }],
    }),

    createAnswer: builder.mutation<AnswerDto, CreateAnswerDto>({
      query: (body) => ({ url: 'Answer', method: 'POST', body }),
      invalidatesTags: (r, e, body) => [{ type: 'Answer', id: `Q-${body.questionId}` }],
    }),

    updateAnswer: builder.mutation<AnswerDto, { id: number; data: UpdateAnswerDto & { questionId: number } }>({
      query: ({ id, data }) => ({
        url: 'Answer',
        method: 'PATCH',
        body: { id, ...data },
      }),
      invalidatesTags: (r, e, { data }) => [{ type: 'Answer', id: `Q-${data.questionId}` }],
    }),

    deleteAnswer: builder.mutation<void, { id: number; questionId: number }>({
      query: ({ id }) => ({ url: `Answer/${id}`, method: 'DELETE' }),
      invalidatesTags: (r, e, { questionId }) => [{ type: 'Answer', id: `Q-${questionId}` }],
    }),
  }),
});

export const {
  useLoginMutation,
  useGetUsersQuery,
  useCreateUserMutation,
  useGetUserByIdQuery,
  usePendingAdminRequestsQuery,
  usePendingPrivilegeRequestsQuery,
  useUpdateUserMutation,
  useDeleteUserMutation,
  useRequestAdminMutation,
  useApproveAdminMutation,
  useRevokeAdminMutation,
  useRejectAdminMutation,
  useRequestPrivilegeMutation,
  useApprovePrivilegeMutation,
  useRevokePrivilegeMutation,
  useRejectPrivilegeMutation,
  useGetQuestionsQuery,
  useCreateQuestionMutation,
  useUpdateQuestionMutation,
  useGetQuestionByIdQuery,
  useDeleteQuestionMutation,
  useEndQuestionThreadMutation,
  useGetAnswersByQuestionQuery,
  useCreateAnswerMutation,
  useUpdateAnswerMutation,
  useDeleteAnswerMutation,
} = apiSlice;
