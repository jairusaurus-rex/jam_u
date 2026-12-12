import { faArrowRight } from '@fortawesome/free-solid-svg-icons/faArrowRight'
import type { RequestCourseItemType } from '../types/RequestCourseListType'
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome'
import { registrationStatusCodesENUM } from '../types/Enum';

interface RequestCourseCardProps {
  request: RequestCourseItemType,
  adminOverride: (studentCourseId: number, studentId: number, statusId: number) => void;
}

export const RequestCourseCard = ({ request, adminOverride }: RequestCourseCardProps) => {
  const statusColors: Record<string, string> = {
    passed: 'text-green-800 dark:text-green-300',
    alreadypassed: 'text-green-800 dark:text-green-300',
    open: 'text-gray-800 dark:text-gray-300',
    accepted: 'text-blue-800 dark:text-blue-300',
    requested: 'text-yellow-800 dark:text-yellow-200',
    rejected: 'text-red-800 dark:text-red-300',
    dropped: 'text-orange-800 dark:text-orange-300',
  };
  return (
  <article className="flex h-full flex-col rounded-xl border border-slate-200 bg-white p-5 text-left shadow-sm dark:border-slate-700 dark:bg-slate-900">
    <header className="border-b border-slate-200 pb-3 dark:border-slate-700">
      <div className="flex gap-1 sm:gap-2 md:gap-3">
        <div className="col-span-3">
          <p className="text-xs font-medium uppercase tracking-wide text-slate-500 dark:text-slate-400">
            Student
          </p>
          <p className="mt-1 text-lg font-semibold text-slate-900 dark:text-white">
            {request.studentFirstName} {request.studentLastName}
          </p>

        </div>
        <div className="col-span-1 flex items-center justify-center">
          <FontAwesomeIcon
              icon={faArrowRight}
              aria-hidden="true"
              className="text-lg sm:text-xl md:text-2xl text-green-700 dark:text-green-400"
            />
        </div>
        <div className="col-span-3 ">
          <p className="text-xs font-medium uppercase tracking-wide text-slate-500 dark:text-slate-400">
            Course
          </p>
          <p className="mt-1 text-lg font-semibold text-slate-900 dark:text-white">
            <span className="font-semibold text-green-700 dark:text-green-400">{request.courseNumber}</span> - {request.courseName}
          </p>
        </div>
      </div>
    </header>

    <dl className="mt-3 flex flex-rows justify-between gap-x-3 gap-y-2 text-sm">
      <div>
        <p className="text-slate-500 dark:text-slate-400">Department</p>
        <p className="font-medium text-slate-900 dark:text-slate-100">{request.department}</p>
      </div>
      <div>
        <p className="text-slate-500 dark:text-slate-400">Term</p>
        <p className="font-medium text-slate-900 dark:text-slate-100">
          {request.semester} {request.year}
        </p>
      </div>
      <div>
        <p className="text-slate-500 dark:text-slate-400">Start date</p>
        <p className="font-medium text-slate-900 dark:text-slate-100">{request.startDate ?? 'Not scheduled'}</p>
      </div>
    </dl>

    <section className="mt-4 border-t border-slate-200 pt-3 dark:border-slate-700">
      <h3 className="text-sm font-semibold text-slate-800 dark:text-slate-200">Prerequisites</h3>
      {request.prerequisites.length > 0 ? (
        <ul className="mt-2 flex flex-wrap gap-2">
          {request.prerequisites.map((prerequisite) => (
            <li
              key={prerequisite.id}
              className="rounded-md bg-slate-100 px-2.5 py-1 text-xs text-slate-700 dark:bg-slate-800 dark:text-slate-300"
            >
              {prerequisite.courseNumber} · {prerequisite.name}
              <span className={prerequisite.isPassed ? 'ml-1 text-green-700 dark:text-green-400' : 'ml-1 text-amber-700 dark:text-amber-400'}>
                {prerequisite.isPassed ? 'Passed' : 'Not passed'}
              </span>
            </li>
          ))}
        </ul>
      ) : (
        <p className="mt-1 text-sm text-slate-500 dark:text-slate-400">None</p>
      )}
    </section>
    <section className="mt-4 border-t border-slate-200 pt-3 dark:border-slate-700">
      <h3 className="text-sm font-semibold text-slate-800 dark:text-slate-200">Student course history</h3>
      {request.studentCourseHistory.length > 0 ? (
        <div className="mt-2 overflow-x-auto">
          <table className="w-full  text-left text-xs">

            <tbody className="divide-y divide-slate-200 dark:divide-slate-700">
              {request.studentCourseHistory.map((course, index) => {
            const normalizedStatus = course.status.trim().replace(/\s+/g, '').toLowerCase()
            const statusColor = statusColors[normalizedStatus] ?? statusColors.open

            return (
              <tr
                key={`${course.courseNumber}-${course.statusId}-${index}`}
              >
                <td className="px-2 py-2 font-medium text-slate-700 dark:text-slate-300">{course.courseNumber}</td>
                <td className="px-2 py-2 text-slate-700 dark:text-slate-300">{course.courseName}</td>
                <td className="whitespace-nowrap px-2 py-2 text-slate-700 dark:text-slate-300">
                  {course.semester} {course.year}
                </td>
                <td className="px-2 py-2">
                  <span className={`inline-flex rounded-full bg-slate-100 px-2 py-0.5 font-medium dark:bg-slate-800 ${statusColor}`}>
                  {course.status}
                  </span>
                </td>
              </tr>
            )
          })}
            </tbody>
          </table>
        </div>
      ) : (
        <p className="mt-1 text-sm text-slate-500 dark:text-slate-400">No course history</p>
      )}
    </section>
    <section className="mt-auto  border-t border-slate-200 pt-3 dark:border-slate-700">
      <div className="grid grid-cols-2 gap-1 sm:gap-2 md:gap-3 lg:gap-3 xl:gap-4">
        <button
          className="w-full rounded-lg p-2 text-sm font-semibold transition hover:bg-gray-700 focus:outline-none focus:ring-2 focus:ring-gray-500 focus:ring-offset-2 bg-gray-100 text-gray-800 dark:bg-gray-950 dark:text-gray-200"
          onClick={() => adminOverride(request.studentCourseId, request.studentId, registrationStatusCodesENUM.REJECTED)}
        >
          Reject
        </button>
        <button 
        className="w-full rounded-lg p-2 text-sm font-semibold transition hover:bg-green-700 focus:outline-none focus:ring-2 focus:ring-green-500 focus:ring-offset-2 bg-green-100 text-green-800 dark:bg-green-950 dark:text-green-200"
        onClick={() => adminOverride(request.studentCourseId, request.studentId, registrationStatusCodesENUM.ACCEPTED)}
        >
          Accept
        </button>
        
      </div>
    </section>
  </article>
  )
}

export default RequestCourseCard
