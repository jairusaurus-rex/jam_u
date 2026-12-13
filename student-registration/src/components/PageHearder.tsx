import logoImage from "../assets/JaMLogo.png";
import { LogoutButton } from "./LogoutButton";


interface PageHeaderProps {
  title: string
}

export const PapeHeader = ({ title }: PageHeaderProps) => {
  
  return (
    <article className="bg-white dark:bg-slate-800 flex items-center justify-between gap-4">
      <img src={logoImage} alt="" className="w-32" />
      <div>
        {title}
      </div>
      <div className="flex">
        <p>name here</p>
        <LogoutButton />
      </div>
    </article>
  )
}

export default PapeHeader
