export interface CoursePrerequisite {
  id: number
  name: string
  courseNumber: string
}

export interface CourseOffering {
  id: number
  semester: string
  startDate: string | null
  year: number
  status: string
}

export interface Course {
  id: number
  name: string
  courseNumber: string
  department: string
  description: string
  prerequisites: CoursePrerequisite[]
  courseOfferings: CourseOffering[]
}
