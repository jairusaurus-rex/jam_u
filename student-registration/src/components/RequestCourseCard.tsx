import type { RequestCourseListType } from '../types/RequestCourseListType'

interface RequestCourseCardProps {
  request: RequestCourseListType
}

export const RequestCourseCard = ({ request }: RequestCourseCardProps) => (
  <article className="flex h-full flex-col rounded-xl border border-slate-200 bg-white p-5 text-left shadow-sm dark:border-slate-700 dark:bg-slate-900">
    <header className="border-b border-slate-200 pb-3 dark:border-slate-700">
      <p className="text-xs font-medium uppercase tracking-wide text-slate-500 dark:text-slate-400">
        Student
      </p>
      <h2 className="mt-1 text-lg font-semibold text-slate-900 dark:text-white">
        {request.studentFirstName} {request.studentLastName}
      </h2>
      <p className="mt-1 text-sm font-semibold text-green-700 dark:text-green-400">
        {request.courseNumber} <span className="text-slate-900 dark:text-slate-100">· {request.courseName}</span>
      </p>
    </header>

    <dl className="mt-3 grid grid-cols-2 gap-x-3 gap-y-2 text-sm">
      <div>
        <dt className="text-slate-500 dark:text-slate-400">Department</dt>
        <dd className="font-medium text-slate-900 dark:text-slate-100">{request.department}</dd>
      </div>
      <div>
        <dt className="text-slate-500 dark:text-slate-400">Term</dt>
        <dd className="font-medium text-slate-900 dark:text-slate-100">
          {request.semester} {request.year}
        </dd>
      </div>
      <div>
        <dt className="text-slate-500 dark:text-slate-400">Start date</dt>
        <dd className="font-medium text-slate-900 dark:text-slate-100">{request.startDate ?? 'Not scheduled'}</dd>
      </div>
      <div>
        <dt className="text-slate-500 dark:text-slate-400">Request ID</dt>
        <dd className="font-medium text-slate-900 dark:text-slate-100">{request.studentCourseId}</dd>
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
          {request.studentCourseHistory.map((course, index) => (
            <li
              key={`${course.courseNumber}-${course.statusId}-${index}`}
              className="flex items-start justify-between gap-2 text-xs"
            >
              <span className="text-slate-700 dark:text-slate-300">
                {course.courseNumber} · {course.courseName}
              </span>
              <span className="shrink-0 rounded-full bg-slate-100 px-2 py-0.5 font-medium text-slate-700 dark:bg-slate-800 dark:text-slate-300">
                {course.status}{course.isPassed ? ' · Passed' : ''}
              </span>
            </li>
          ))}
        </ul>
      ) : (
        <p className="mt-1 text-sm text-slate-500 dark:text-slate-400">No course history</p>
      )}
    </section>
  </article>
)

export default RequestCourseCard
