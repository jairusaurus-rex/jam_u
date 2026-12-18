import type { CourseItemType } from '../types/CourseItemType'
import { registrationStatusCodesENUM } from '../types/Enum';

interface CourseCardProps {
  course: CourseItemType,
  overRideButtonHidden: boolean
  requestCourse: (id: number) => void;
  dropCourse: (id: number) => void;
}

export const CourseCard = ({ course, overRideButtonHidden, requestCourse, dropCourse }: CourseCardProps) => {
  const statusColors: Record<string, string> = {
    passed: 'bg-green-100 text-green-800 dark:bg-green-950 dark:text-green-300',
    alreadypassed: 'bg-green-100 text-green-800 dark:bg-green-950 dark:text-green-300',
    open: 'bg-gray-100 text-gray-800 dark:bg-gray-950 dark:text-gray-300',
    accepted: 'bg-blue-100 text-blue-800 dark:bg-blue-950 dark:text-blue-300',
    alreadyaccepted: 'bg-blue-100 text-blue-800 dark:bg-blue-950 dark:text-blue-300',
    requested: 'bg-yellow-100 text-yellow-800 dark:bg-yellow-600 dark:text-yellow-200',
    alreadyrequested: 'bg-yellow-100 text-yellow-800 dark:bg-yellow-600 dark:text-yellow-200',
    rejected: 'bg-red-100 text-red-800 dark:bg-red-950 dark:text-red-300',
    alreadyrejected: 'bg-red-100 text-red-800 dark:bg-red-950 dark:text-red-300',
    dropped: 'bg-orange-100 text-orange-800 dark:bg-orange-950 dark:text-orange-300',
  };

  return (
    <article className="flex h-full flex-col rounded-xl border border-slate-200 bg-white p-5 text-left shadow-sm transition hover:-translate-y-0.5 hover:border-green-600 hover:shadow-md dark:border-slate-700 dark:bg-slate-900 dark:hover:border-green-500">
      <div className="flex items-start justify-between gap-3">
        <div>
          <p>
            <span className="text-sm font-semibold tracking-wide text-green-700 dark:text-green-400 mr-1">
              {course.courseNumber} 

            </span>
          <span className="text-sm font-semibold tracking-wide text-slate-900 dark:text-white">
             - {course.name}
          </span>
          </p>
        </div>
      </div>
      <div className="flex items-start justify-between gap-2 border-t border-slate-200 mt-2 pt-2 dark:border-slate-700">
        <p className="mt-2 text-xs font-medium text-slate-600 dark:text-slate-300">
          <span className="text-slate-500 dark:text-slate-400">Dept: </span>
          <span className="font-medium text-slate-900 dark:text-slate-100">{course.department}</span>
        </p>
        <span className={`shrink-0 rounded-full px-3 py-1 text-xs font-semibold ${
          statusColors[course.status?.replace(/\s+/g, '').toLowerCase()] || statusColors.open
        }`}>
          {course.status || 'Open'}
        </span>
      </div>

      <dl className="mt-2 grid grid-cols-2 gap-3 border-t border-slate-200 pt-2 text-xs dark:border-slate-700">
        <div>
          <span className="text-slate-500 dark:text-slate-400">Semester: </span>
          <span className="font-medium text-slate-900 dark:text-slate-100">{course.semester}</span>
        </div>
        <div>
          <span className="text-slate-500 dark:text-slate-400">Year: </span>
          <span className="font-medium text-slate-900 dark:text-slate-100">{course.year}</span>
        </div>
      </dl>

      <div className="mt-4">
        <p className="text-xs font-semibold text-slate-800 dark:text-slate-200">
          Prerequisites
        </p>
        {course.prerequisites.length > 0 ? (
          <ul className="mt-2 flex flex-wrap gap-2">
            {course.prerequisites.map((prerequisite) => (
              <li
                key={prerequisite.id}
                className="rounded-md bg-slate-100 px-2.5 py-1 text-xs text-slate-700 dark:bg-slate-800 dark:text-slate-300"
              >
                {prerequisite.courseNumber} · {prerequisite.name}
                {prerequisite.isPassed && (
                  <span className="ml-1 text-green-600 dark:text-green-400"> (Passed) </span>
                )}
              </li>
            ))}
          </ul>
        ) : (
          <p className="mt-1 text-sm text-slate-500 dark:text-slate-400">None</p>
        )}
      </div>

      <div className="mt-auto pt-4">
        {
          (
             overRideButtonHidden ||
             (course.startDate && new Date(course.startDate) > new Date() && (course.status === '' || course.statusId === registrationStatusCodesENUM.DROPPED) && course.prerequisites.every((p) => p.isPassed))           
          )&&
        <button
          className="w-full rounded-lg p-2 text-sm font-semibold transition hover:bg-green-700 focus:outline-none focus:ring-2 focus:ring-green-500 focus:ring-offset-2 bg-green-100 text-green-800 dark:bg-green-950 dark:text-green-200"
          onClick={() => requestCourse(course.offeringId)}
        >
          Request Course 
        </button>
        }
        {
          (
            overRideButtonHidden ||
            (course.statusId === registrationStatusCodesENUM.REQUESTED  || course.statusId === registrationStatusCodesENUM.REJECTED || course.statusId === registrationStatusCodesENUM.ACCEPTED) && course.prerequisites.every((p) => p.isPassed)           
          ) && 
        <button 
        className="mt-1 w-full rounded-lg p-2 text-sm font-semibold transition hover:bg-yellow-700 focus:outline-none focus:ring-2 focus:ring-yellow-500 focus:ring-offset-2 bg-yellow-100 text-yellow-800 dark:bg-yellow-600 dark:text-yellow-100"
        onClick={() => dropCourse(course.offeringId)}
        >
          Drop Course
        </button>
        }
      </div>
    </article>
  )
}

export default CourseCard
