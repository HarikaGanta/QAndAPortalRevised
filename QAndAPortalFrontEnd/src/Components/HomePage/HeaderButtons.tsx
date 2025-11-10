import { useNavigate } from 'react-router-dom';
import { useAppDispatch, useAppSelector } from '../../hooks';
import type { RootState } from '../../Store/Store';
import { logout } from '../../Store/Slices/userSlice';
import { Status, UserRole } from '../../Types/Dto';

export default function HeaderButtons() {
  const navigate = useNavigate();
  const dispatch = useAppDispatch();
  const { isLoggedIn, currentUser } = useAppSelector((state: RootState) => state.user);

  const handleLogout = () => dispatch(logout());

  // Define button sets
  const guestButtons = [
    { label: 'Login', onClick: () => navigate('/login') },
    { label: 'Register', onClick: () => navigate('/register') },
  ];

  const userButtons = [
    { label: 'Logout', onClick: handleLogout }
  ];

  const adminButtons = [
    { label: 'Pending Admin Requests', onClick: () => navigate('/pending-admin-requests') },
    { label: 'Pending Privilege Requests', onClick: () => navigate('/pending-privilege-requests') },
    { label: 'Post Question', onClick: () => navigate('/post-question') },
    { label: 'Logout', onClick: handleLogout },
  ];
  const postObj={ label: 'Post Question', onClick: () => navigate('/post-question') };
  
  if(currentUser?.privilege==Status.Approved){
    // userButtons.push(postObj);
  }
  const buttonsToRender = !isLoggedIn
    ? guestButtons
    : currentUser?.role == UserRole.Admin
      ? adminButtons
      : userButtons;

  return (
    <div className="auth-buttons">
      <p>{currentUser?.name}</p>
      {
        buttonsToRender.map((btn, idx) => (
          <button key={idx} className="r-btn" onClick={btn.onClick}>
            {btn.label}
          </button>
        ))}
    </div>
  );
}
