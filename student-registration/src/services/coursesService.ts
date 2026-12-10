import type { Course } from '../types/Course'

export const getCoursesByUserId = async (userId: number): Promise<Course[]> => {
  const response = await fetch(`/api/courses/${userId}`)

  if (!response.ok) {
    throw new Error(`Unable to retrieve courses (HTTP ${response.status}).`)
  }

  const courses: Course[] = await response.json()
  console.log(`Courses for user ${userId}:`, courses)
  return courses
}
