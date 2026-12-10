import type { Course } from '../types/Course'
import { CourseCard } from './CourseCard'

interface CoursesGridProps {
  courses: Course[]
}

export const CoursesGrid = ({ courses }: CoursesGridProps) => (
  <div className="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
    {courses.map((course) => (
      <CourseCard
        key={`${course.id}-${course.year}-${course.semester}-${course.startDate ?? 'undated'}`}
        course={course}
      />
    ))}
  </div>
)

export default CoursesGrid
