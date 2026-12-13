import { createBrowserRouter, Navigate } from "react-router-dom";
import type { ReactNode } from "react";
import { Login } from "../pages/Login";
import { StudentPortal } from "../pages/StudentPortal";
import { AdminPortal } from "../pages/AdminPortal";

const RequireRole = ({ role, children }: { role: string; children: ReactNode }) => {
    const accessToken = sessionStorage.getItem("accessToken");
    const userRole = sessionStorage.getItem("role");

    return accessToken && userRole?.toLowerCase() === role
        ? children
        : <Navigate to="/" replace />;
};

const MainRouter = createBrowserRouter([
    {
        path: "/",
        element: <Login />
    },
    {
        path: "/student-portal",
        element: <RequireRole role="student"><StudentPortal /></RequireRole>
    },
    {
        path: "/admin-portal",
        element: <RequireRole role="admin"><AdminPortal /></RequireRole>
    },
]);

export default MainRouter;