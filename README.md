# RipSim interview

Welcome. You have three questions and about 75 minutes. Everything you need is installed.

## The questions

| # | Topic | Time | Read | What you hand in |
|---|-------|------|------|------------------|
| 1 | Find the correct implementation of four | 15 min | [Question 1](questions/01-reasoning.md) | A short written answer in [answers/01.md](answers/01.md) |
| 2 | Review a pull request that a model wrote | 20 min | [Question 2](questions/02-review.md) | Comments on the lines of the pull request |
| 3 | Build a feature | 40 min | [Question 3](questions/03-feature.md) | Code and tests |

Select a link to open the file. Select the **RipSim interview** tab to come back to this page.

## The buttons

The bar at the bottom of the window has four buttons.

![The bar at the bottom of the window, with the four buttons](images/buttons.png)

| Button                | What it does                                                    |
|-----------------------|-----------------------------------------------------------------|
| **Open pull request** | Question 2: opens all files of the pull request as one diff.    |
| **Run tests**         | Runs all tests.                                                 |
| **Check answers**     | Makes sure questions 1 and 2 have an answer in the correct format. |
| **Submit**            | Checks the answers, then opens a pull request with your work.   |

The other two items in the bar are part of the editor. The first shows the number of errors and warnings in the code. The last shows the number of forwarded ports. You do not need them.

Select **Submit** one time, when you finish.

## The AI assistant

Type `claude` in the terminal to start the assistant. It has a limited budget for the full interview, and the budget does not come back when it is spent. You decide where to use it.

If the assistant asks you to log in, or says it has no API key, close it and run `scripts/setup-assistant.sh` in the terminal. Then start `claude` again.

The **Submit** button adds the assistant transcripts to your pull request. The reviewers read them to see how you work with the assistant.

You can use the internet for documentation. Ask the interviewer if a question is not clear.
