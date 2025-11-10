// components/admin/UserApprovalList.tsx
import React from 'react';
import { type UserDto, Status } from '../../Types/Dto';
import './UserApprovalList.css';

interface UserApprovalListProps {
  title: string;
  users: UserDto[];
  type: 'admin' | 'privilege'; // to know which status to check
  onApprove: (userId: number) => void;
  onReject: (userId: number) => void;
  onRevoke: (userId: number) => void;
}

export const UserApprovalList: React.FC<UserApprovalListProps> = ({
  title,
  users,
  type,
  onApprove,
  onReject,
  onRevoke,
}) => {
  const getStatus = (user: UserDto) =>
    type === 'admin' ? user.adminStatus : user.privilege;

  return (
    <div className="user-approval-container">
      <h2 className="user-approval-title">{title}</h2>

      {users.length === 0 && <p>No users found.</p>}

      <ul className="user-approval-list">
        {users.map((u) => {
          const status = getStatus(u);

          return (
            <li key={u.userId} className="user-approval-item">
              <div className="user-info">
                <strong>{u.name}</strong> ({u.email})
              </div>
              {/* <div className="status">Status: {Status[status]}</div> */}

              {/* Requested: show Approve + Reject */}
              {status === Status.Requeste && (
                <div className="actions">
                  <button
                    className="approve-btn"
                    onClick={() => onApprove(u.userId)}
                  >
                    Approve
                  </button>
                  <button
                    className="reject-btn"
                    onClick={() => onReject(u.userId)}
                  >
                    Reject
                  </button>
                </div>
              )}

              {/* Approved: show Revoke */}
              {status === Status.Approved && (
                <div className="actions">
                  <button
                    className="revoke-btn"
                    onClick={() => onRevoke(u.userId)}
                  >
                    Revoke
                  </button>
                </div>
              )}
            </li>
          );
        })}
      </ul>
    </div>
  );
};
