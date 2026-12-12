export type CourseFilters = {
  list: 'available' | 'my-stuff'
  semester: string
  sort: 'name' | 'department' | 'semester'
  search: string
}