import type { Course } from '../types/Course'

interface CourseCardProps {
  course: Course
}

export const CourseCard = ({ course }: CourseCardProps) => {
  const startDate = course.startDate
    ? new Date(`${course.startDate}T00:00:00`).toLocaleDateString()
    : 'To be announced'

  return (
    <article className="flex h-full flex-col rounded-xl border border-slate-200 bg-white p-5 text-left shadow-sm transition hover:-translate-y-0.5 hover:border-green-600 hover:shadow-md dark:border-slate-700 dark:bg-slate-900 dark:hover:border-green-500">
      <div className="flex items-start justify-between gap-3">
        <div>
          <p className="text-sm font-semibold tracking-wide text-green-700 dark:text-green-400">
            {course.courseNumber}
          </p>
          <h3 className="mt-1 text-xl font-bold text-slate-900 dark:text-white">
            {course.name}
          </h3>
        </div>
        <span className="shrink-0 rounded-full bg-green-100 px-3 py-1 text-xs font-semibold text-green-800 dark:bg-green-950 dark:text-green-300">
          {course.status || 'No status'}
        </span>
      </div>

      <p className="mt-2 text-sm font-medium text-slate-600 dark:text-slate-300">
        {course.department}
      </p>
      <p className="mt-4 flex-1 text-sm leading-6 text-slate-700 dark:text-slate-300">
        {course.description || 'No course description available.'}
      </p>

      <dl className="mt-5 grid grid-cols-2 gap-3 border-t border-slate-200 pt-4 text-sm dark:border-slate-700">
        <div>
          <dt className="text-slate-500 dark:text-slate-400">Semester</dt>
          <dd className="font-medium text-slate-900 dark:text-slate-100">{course.semester}</dd>
        </div>
        <div>
          <dt className="text-slate-500 dark:text-slate-400">Year</dt>
          <dd className="font-medium text-slate-900 dark:text-slate-100">{course.year}</dd>
        </div>
        <div className="col-span-2">
          <dt className="text-slate-500 dark:text-slate-400">Start date</dt>
          <dd className="font-medium text-slate-900 dark:text-slate-100">{startDate}</dd>
        </div>
      </dl>

      <div className="mt-4">
        <h4 className="text-sm font-semibold text-slate-800 dark:text-slate-200">
          Prerequisites
        </h4>
        {course.prerequisites.length > 0 ? (
          <ul className="mt-2 flex flex-wrap gap-2">
            {course.prerequisites.map((prerequisite) => (
              <li
                key={prerequisite.id}
                className="rounded-md bg-slate-100 px-2.5 py-1 text-xs text-slate-700 dark:bg-slate-800 dark:text-slate-300"
              >
                {prerequisite.courseNumber} · {prerequisite.name}
              </li>
            ))}
          </ul>
        ) : (
          <p className="mt-1 text-sm text-slate-500 dark:text-slate-400">None</p>
        )}
      </div>
    </article>
  )
}

export default CourseCard
