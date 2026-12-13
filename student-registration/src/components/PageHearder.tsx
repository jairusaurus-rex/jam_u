import logoImage from "../assets/JaMLogo.png";
import { LogoutButton } from "./LogoutButton";


interface PageHeaderProps {
  title: string
}

export const PapeHeader = ({ title }: PageHeaderProps) => {
  
  return (
    <article className="w-full p-0 sm:p-1 md:p-2 lg:p-3 xl:p-4 bg-white dark:bg-slate-800 flex items-center justify-between gap-4">
      <img src={logoImage} alt="" className="w-16 md:w-32 lg:w-48 xl:w-64" />
      <div className=" text-green-600 text-lg lg:text-xl xl:text-2xl">
        {title}
      </div>
      <div className="flex items-center gap-2 ">
        <p>name here</p>
        <LogoutButton />
      </div>
    </article>
  )
}

export default PapeHeader
