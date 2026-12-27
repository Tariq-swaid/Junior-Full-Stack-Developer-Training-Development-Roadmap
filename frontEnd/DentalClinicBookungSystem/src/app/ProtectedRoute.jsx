import { Navigate, useLocation } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { PageLoader } from "../components/loaders/PageLoader";
import { ErrorPage } from "../pages/ErrorPage";

export function ProtectedRoute({ allowedRoles, children }) {
  const { isAuthenticated, isBootstrapping, roleId } = useAuth();
  const location = useLocation();

  if (isBootstrapping) return <PageLoader />;

  if (!isAuthenticated) {
    return <Navigate to="/login" replace state={{ from: location.pathname }} />;
  }

  if (
    Array.isArray(allowedRoles) &&
    allowedRoles.length > 0 &&
    !allowedRoles.includes(roleId)
  ) {
    return <ErrorPage status={403} />;
  }

  return children;
}
