# Question 02: review a pull request (about 20 minutes)

An AI model wrote a pull request. It adds an endpoint that returns the progress of an order. You are the reviewer.

## How to review

1. Select **Open pull request** in the bar at the bottom of the window. All files of the pull request open as one diff in one tab. Added lines are green and removed lines are red.
2. When you find a defect, select the lines that have it.
3. Right-click the selection and select **Add review comment on the selected lines**. The `+` in the margin and `Ctrl+Alt+F` do the same.
4. Write the comment: what is wrong, which request fails, and the fix.
5. Select the severity button: **Add as Critical**, **Add as Must fix** or **Add as Bug**.

The comment stays on the lines in the diff. To remove a comment, select the bin icon on it.

That is the full task. You write no summary. The **Submit** button sends your comments with your work.

The [description](02-pull-request/description.md) of the pull request is what the author says the change does. Do not trust it. Compare each claim with the code.

## Severity

Each comment gets one of these three labels.

| Severity   | Meaning                                                                          |
|------------|----------------------------------------------------------------------------------|
| `Critical` | A security defect, or wrong data that goes to a customer.                        |
| `Must fix` | Wrong behavior that a normal request causes, or a change the merge must wait for. |
| `Bug`      | Wrong behavior that occurs only for an unusual input or state.                   |

A comment has more value when it names the request that gives the wrong result.
