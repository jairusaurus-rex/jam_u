import { createBrowserRouter } from "react-router-dom";
import App from "../App";
import { StudentPortal } from "../pages/StudentPortal";
import { AdminPortal } from "../pages/AdminPortal";


const MainRouter = createBrowserRouter([
    {


        path: "/",
        element: <App />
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