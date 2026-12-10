# Add order progress endpoint

## Summary

This PR adds `GET api/v1/orders/{id}/progress`, which returns the status of an order and the percentage of its profiles that are delivered. The operator dashboard polls this endpoint every few seconds while an order runs.

## Changes

- ✅ New `OrderProgressEndpoint` in the `Features/OrderProgress` slice
- ✅ New `OrderProgressResponse` record
- ✅ Robust error handling: an invalid or unknown id returns `404 Not Found`
- ✅ Tenant isolation is enforced in the same way as the other order endpoints
- ✅ Efficient: the delivered count is computed in the database
- ✅ Comprehensive test coverage for the success path and the error paths

## Testing

All tests pass. The new tests cover an existing order, an unknown order and an invalid id.

## Notes

The percentage is clamped to 100 as a defensive measure, so the dashboard can never show an impossible value.
