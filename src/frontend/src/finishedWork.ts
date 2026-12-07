/** The line under the diagram saying how much finished work it leaves out. */
export function finishedNotShown(count: number): string {
  return count === 1 ? '1 finished card not shown.' : `${count} finished cards not shown.`
}
