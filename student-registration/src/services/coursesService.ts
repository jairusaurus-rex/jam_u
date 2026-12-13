import type { CourseItemType } from '../types/CourseItemType'

export const getCoursesByUserId = async (): Promise<CourseItemType[]> => {
  const accessToken = sessionStorage.getItem('accessToken')
  const response = await fetch('/api/courses', {
    headers: accessToken ? { Authorization: `Bearer ${accessToken}` } : undefined,
  })

  if (!response.ok) {
    throw new Error(`Unable to retrieve courses (HTTP ${response.status}).`)
  }

  const courses: CourseItemType[] = await response.json()
  return courses
}
