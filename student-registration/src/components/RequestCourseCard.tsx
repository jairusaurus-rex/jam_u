import { faArrowRight } from '@fortawesome/free-solid-svg-icons/faArrowRight'
import type { RequestCourseListType } from '../types/RequestCourseListType'
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome'

interface RequestCourseCardProps {
  request: RequestCourseListType
}

export const RequestCourseCard = ({ request }: RequestCourseCardProps) => {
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
        <ul className="mt-2 space-y-2">
          {request.studentCourseHistory.map((course, index) => {
            const normalizedStatus = course.status.trim().replace(/\s+/g, '').toLowerCase()
            const statusColor = statusColors[normalizedStatus] ?? statusColors.open

            return (
              <li
                key={`${course.courseNumber}-${course.statusId}-${index}`}
                className="flex items-start justify-between gap-2 text-xs"
              >
                <span className="text-slate-700 dark:text-slate-300">
                  {course.courseNumber} - {course.courseName} - {course.semester} {course.year}
                </span>
                <span className={`shrink-0 rounded-full bg-slate-100 px-2 py-0.5 font-medium dark:bg-slate-800 ${statusColor}`}>
                  {course.status}
                </span>
              </li>
            )
          })}
        </ul>
      ) : (
        <p className="mt-1 text-sm text-slate-500 dark:text-slate-400">No course history</p>
      )}
    </section>
  </article>
  )
}

export default RequestCourseCard
