# Question 03: build a feature (about 40 minutes)

Implement [SerialAllocator](../src/Interview.Serials/SerialAllocator.cs). The ticket below specifies the behavior. The starter tests are in [SerialAllocatorTest](../test/Interview.Serials.Test/SerialAllocatorTest.cs).

You have an AI assistant with a limited budget. Type `claude` in the terminal to start it. The budget is sufficient for this feature if you plan your requests. It does not come back when it is spent.

Do not change the public signatures of `SerialAllocator` or `SerialRange`. The reviewers run more tests than the starter tests.

## The ticket

**As** the order service, **I want** to reserve serial numbers for an order, **so that** two orders never get the same serial number.

1. The constructor takes the serial numbers that are free. The ranges can be in any sequence and can overlap. The constructor does not change the list that the caller gives it.
2. `FreeRanges` returns the free serial numbers in ascending sequence, with no two ranges that overlap or touch.
3. `Allocate(orderId, count)` gives the order the `count` lowest free serial numbers and removes them from the pool. It returns them in ascending sequence, with no two ranges that overlap or touch.
4. If the pool has fewer than `count` free serial numbers, `Allocate` throws `InvalidOperationException` and the pool does not change. The message gives the requested count and the available count.
5. If `count` is less than 1, `Allocate` throws `ArgumentOutOfRangeException`.
6. The order service retries a request after a timeout. A second `Allocate` for an order that already holds serial numbers returns the same ranges and takes nothing from the pool.
7. If that second `Allocate` has a different `count`, it throws `InvalidOperationException`. The message names the order and gives the two counts.
8. `Release(orderId)` returns the serial numbers of the order to the pool. After a release, the order can allocate again.
9. `Release` for an order that holds no serial numbers throws `InvalidOperationException`. The message names the order.
10. Serial numbers go from 0 to `long.MaxValue`.

**Notes from the product owner**

- The order service calls one allocator from many requests at the same time.
- Operators prefer one continuous range for an order when the pool has a range that is large enough.

## Your task

1. Read the ticket and the code in `src/Interview.Serials`. You can use code that is already in the repository.
2. Implement the feature and add tests.
3. Select **Submit**.

That is the full task. You write no summary. Where the ticket is not clear, make a decision and put a short code comment at that place.
