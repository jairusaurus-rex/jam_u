import { createBrowserRouter } from "react-router-dom";
import { Login } from "../pages/Login";
import { StudentPortal } from "../pages/StudentPortal";
import { AdminPortal } from "../pages/AdminPortal";


const MainRouter = createBrowserRouter([
    {
        path: "/",
        element: <Login />
    },
    {
        path: "/student-portal",
        element: <StudentPortal />
    },
    {
        path: "/admin-portal",
        element: <AdminPortal />
    },
]);

export default MainRouter;