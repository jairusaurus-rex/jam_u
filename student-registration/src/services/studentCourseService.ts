export type StudentCourseRequest = {
  studentId: number
  courseId: number
}

export const requestStudentCourse = async ({
  studentId,
  courseId,
}: StudentCourseRequest): Promise<void> => {
  const response = await fetch('/api/studentcourse/request', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ studentId, courseId }),
  })

  if (!response.ok) {
    throw new Error(`Unable to request course (HTTP ${response.status}).`)
  }
}
