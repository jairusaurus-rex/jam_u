import { useEffect, useState } from "react";
import logoImage from "../assets/JaMLogo.png";
import { getUserInfo } from "../services/authService";
import { LogoutButton } from "./LogoutButton";


interface PageHeaderProps {
  title: string
}

export const PapeHeader = ({ title }: PageHeaderProps) => {
  const [userName, setUserName] = useState("Loading...");

  useEffect(() => {
    let isActive = true;

    getUserInfo()
      .then((user) => {
        if (isActive) {
          setUserName(`${user.firstName} ${user.lastName}`.trim());
        }
      })
      .catch((error: unknown) => {
        console.error("Failed to load user information:", error);
        if (isActive) {
          setUserName("Unable to load name");
        }
      });

    return () => {
      isActive = false;
    };
  }, []);

  return (
    <article className="w-full py-0 px-0 sm:px-1 md:px-2 lg:px-3 xl:px-4 bg-white dark:bg-slate-800 flex items-center justify-between gap-4">
      <img src={logoImage} alt="" className="w-16 md:w-32 lg:w-48 xl:w-64" />
      <div className=" text-green-600 text-lg lg:text-xl xl:text-2xl">
        {title}
      </div>
      <div className="flex items-center gap-2 ">
        <p aria-live="polite">{userName}</p>
        <LogoutButton />
      </div>
    </article>
  )
}

export default PapeHeader
