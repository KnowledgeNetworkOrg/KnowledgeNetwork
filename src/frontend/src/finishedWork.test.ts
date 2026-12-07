import { describe, expect, it } from 'vitest'
import { finishedNotShown } from './finishedWork'

describe('finishedNotShown', () => {
  it.each([
    [1, '1 finished card not shown.'],
    [7, '7 finished cards not shown.'],
  ])('says %i hidden cards in words', (count, expected) => {
    expect(finishedNotShown(count)).toBe(expected)
  })
})
