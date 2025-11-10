import { UserApprovalList } from './UserApprovalList/UserApprovalList';
import { usePendingAdminRequestsQuery, useApproveAdminMutation, useRejectAdminMutation, useRevokeAdminMutation } from '../Store/Slices/apiSlice';


export default function AdminRequestsPage() {
  const { data } = usePendingAdminRequestsQuery();
  const users = Array.isArray(data) ? data : [];
  const [approveAdmin] = useApproveAdminMutation();
  const [rejectAdmin] = useRejectAdminMutation();
  const [revokeAdmin] = useRevokeAdminMutation();

  return (
    <UserApprovalList
      title="Admin Approval Requests"
      users={users}
      type="admin"
      onApprove={(id) => approveAdmin(id)}
      onReject={(id) => rejectAdmin(id)}
      onRevoke={(id) => revokeAdmin(id)}
    />

  );
}
