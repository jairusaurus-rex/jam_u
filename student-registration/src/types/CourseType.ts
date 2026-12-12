import type { CoursePrerequisiteType } from "./CoursePrerequisiteType"


export type CourseItemType = {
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
  prerequisites: CoursePrerequisiteType[]
}
