import type { CourseItemType } from '../types/CourseItemType'

export const getCoursesByUserId = async (userId: number): Promise<CourseItemType[]> => {
  const response = await fetch(`/api/courses/${userId}`)

  if (!response.ok) {
    throw new Error(`Unable to retrieve courses (HTTP ${response.status}).`)
  }

  const courses: CourseItemType[] = await response.json()
  console.log(`Courses for user ${userId}:`, courses)
  return courses
}
