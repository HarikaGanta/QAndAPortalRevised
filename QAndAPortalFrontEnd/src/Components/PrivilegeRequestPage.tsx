import { UserApprovalList } from './UserApprovalList/UserApprovalList';
import { usePendingPrivilegeRequestsQuery, useApprovePrivilegeMutation, useRejectPrivilegeMutation, useRevokePrivilegeMutation } from '../Store/Slices/apiSlice';
import type { UserDto } from '../Types/Dto';

export default function PrivilegeRequestsPage() {
  const { data } = usePendingPrivilegeRequestsQuery();
  const users: UserDto[] = Array.isArray(data) ? data : data ? [data] : [];
  const [approvePrivilege] = useApprovePrivilegeMutation();
  const [rejectPrivilege] = useRejectPrivilegeMutation();
  const [revokePrivilege] = useRevokePrivilegeMutation();

  return (
    <UserApprovalList
      title="Privilege Approval Requests"
      users={users}
      type="privilege"
      onApprove={(id) => approvePrivilege(id)}
      onReject={(id) => rejectPrivilege(id)}
      onRevoke={(id) => revokePrivilege(id)}
    />

  );
}
