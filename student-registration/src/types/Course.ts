export interface CoursePrerequisite {
  id: number
  name: string
  courseNumber: string
  isPassed: boolean
}

export type Course = {
  offeringId: number
  courseId: number
  name: string
  courseNumber: string
  department: string
  description: string
  semester: string
  startDate: string | null
  year: number
  status: string
  statusId: number
  prerequisites: CoursePrerequisite[]
}
