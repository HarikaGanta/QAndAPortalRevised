import Login from './Components/Login/Login'
import { Routes, Route } from 'react-router'
// import QuestionsPage from './Components/QuestionPage/QuestionPage'
import HomePage from './Components/HomePage/HomePage'
import Register from './Components/Login/Register'
import { RestrictRoutes } from './Components/RestrictingRoutes'
import AdminRequestsPage from './Components/AdminRequestPage'
import PrivilegeRequestsPage from './Components/PrivilegeRequestPage'
import PostQuestion from './Components/PostQuestion'
// import Layout from './components/Layout';
// import HomePage from './pages/HomePage';
// import Login from './pages/Login';
// import Register from './pages/Register';
// import QuestionsPage from './pages/QuestionsPage';
// import PostQuestion from './pages/PostQuestion';
// import AnswerQuestion from './pages/AnswerQuestion';
// import AdminDashboard from './pages/AdminDashboard';
// import ManageUsers from './pages/ManageUsers';
// import { RestrictRoutes } from './Components/RestrictingRoutes';


function App() {

  return (
    <>
      <Routes>
        <Route path="/" element={<HomePage />} />
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
        <Route element={<RestrictRoutes allowedRoles={['Admin']} />}>
            <Route path="/">
              <Route path="pending-admin-requests" element={<AdminRequestsPage />} />
              <Route path="pending-privilege-requests" element={<PrivilegeRequestsPage />} />
              <Route path="post-question" element={<PostQuestion />} />
            </Route>
          </Route>
        {/* <Route element={<Layout />}>

         Default user routes 
          <Route element={<RestrictRoutes allowedRoles={['user']} />}>
            <Route path="/user">
              <Route path="" element={<QuestionsPage />} />
              <Route path="post-question" element={<PostQuestion />} />
              <Route path="answer/:questionId" element={<AnswerQuestion />} />
            </Route>
          </Route>

          {/* Admin routes 
          <Route element={<RestrictRoutes allowedRoles={['admin']} />}>
            <Route path="/admin">
              <Route path="" element={<AdminDashboard />} />
              <Route path="manage-users" element={<ManageUsers />} />
              <Route path="questions" element={<QuestionsPage />} />
              <Route path="post-question" element={<PostQuestion />} />
              <Route path="answer/:questionId" element={<AnswerQuestion />} />
            </Route>
          </Route>

        </Route> */}
        {/* <Route path='restricted' element={<RestrictRoutes />} /> */}
      </Routes>
    </>
  )
}

export default App
