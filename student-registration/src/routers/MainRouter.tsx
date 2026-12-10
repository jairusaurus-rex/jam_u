import { createBrowserRouter } from "react-router-dom";
import App from "../App";
import { StudentPortal } from "../pages/StudentPortal";


const MainRouter = createBrowserRouter([
    {


        path: "/",
        element: <App />
    },
    {
        path: "/student-portal",
        element: <StudentPortal />
    },
]);

export default MainRouter;