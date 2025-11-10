// src/store/userSlice.ts
import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
import type { UserDto } from '../../Types/Dto';


interface UserState {
  currentUser: UserDto | null;
  token: string | null;
  isLoggedIn: boolean;
}

const initialState: UserState = {
  currentUser: null,
  token: localStorage.getItem('token'),
  isLoggedIn: !!localStorage.getItem('token'),
};

const userSlice = createSlice({
  name: 'user',
  initialState,
  reducers: {
    setCredentials: (state, action: PayloadAction<{ user: UserDto; token: string }>) => {
      state.token = action.payload.token;
      state.currentUser =action.payload.user;
      state.isLoggedIn = true;
      localStorage.setItem('token', action.payload.token);
    },
    logout: (state) => {
      state.currentUser = null;
      state.token = null;
      state.isLoggedIn = false;
      localStorage.removeItem('token');
    },
    setUser: (state, action: PayloadAction<UserDto>) => {
      state.currentUser = action.payload;
    },
  },
});

export const { setCredentials, logout, setUser } = userSlice.actions;
export default userSlice.reducer;
