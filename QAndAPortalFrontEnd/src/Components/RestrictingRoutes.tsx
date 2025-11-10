import { Navigate, Outlet } from 'react-router';
import { useAppSelector } from '../hooks';
import type { RootState } from '../Store/Store';
interface RestrictingRoutesProps {
    allowedRoles: ('Admin' | 'User')[];
}
/**
* @description 
* A route wrapper that restricts access based on user roles.
* If the user is not logged in, redirects to login.
* If the user does not have an allowed role, redirects to a restricted page.
* @param {RestrictingRoutesProps} { allowedRoles }
* @returns {void}
*/
export const RestrictRoutes = ({ allowedRoles }: RestrictingRoutesProps) => {
    const { currentUser } = useAppSelector((state: RootState) => state.user);
    // console.log(currentUser.role)
    if (!currentUser) {
        return <Navigate to="/login" replace/>;
    }
    if (!allowedRoles.includes(currentUser.role)) {
        return <Navigate to="restricted" replace/>;
    }
    return <Outlet />;
};
