# Senior AI Engineer — Discussion Questions

**Interview format:** These open-ended questions are discussed before the practical coding challenge and take about 30 minutes in total. The coding challenge is a separate 90-minute section. There may not be time to explore every question in equal depth; the interviewer may choose where to probe further.

There may not be one correct answer to these questions.

We are interested in how you frame the problem, identify risks, make trade-offs, define evidence, and revise your assumptions.

## 1. Safeguards without removing flexibility

A team wants coding agents to inspect repositories, edit code, run commands, install dependencies, and open pull requests. How would you protect the codebase, credentials, and surrounding systems without making the agents so restricted that developers stop using them?

## 2. Context engineering for an unfamiliar system

You give an agent a large, unfamiliar repository and ask it to implement a feature. It produces a plausible plan after reading only a few files. How would you design the context and investigation process before allowing it to change code?

## 3. Deterministic code versus an LLM

You are building an agent that reviews expense claims. It must extract receipt details, apply policy rules, calculate totals, detect unusual explanations, and decide whether human review is required. Which responsibilities would you implement as deterministic code, which could use an LLM, and why?

## 4. The tests pass

An AI coding agent implements a security-sensitive change. All existing and new tests pass. What additional evidence would you require before deciding that the change is safe to merge?

## 5. Plausible but repeatedly wrong changes

An agent repeatedly produces well-written fixes that compile but do not solve the reported production problem. After three iterations, what would you change in the investigation and agent workflow?

## 6. A reusable team agent harness

You are asked to establish an AI-assisted development workflow for a team, rather than optimize your own personal prompting. What would you put in the repository and development environment so that agents can investigate, implement, test, review, and hand off work consistently?

## 7. Multi-agent decomposition

A task involves architecture analysis, implementation, tests, security review, and documentation. When would you use multiple specialized agents, and how would you prevent duplicated work, conflicting changes, context loss, and one agent propagating another agent's mistake?

## 8. Evaluating an agent before release

You are releasing an agent that can modify repositories and open pull requests. Design a small but credible evaluation approach. What would you measure, what test cases would you select, and what would block release?

## 9. Debugging from traces

A production agent has a rising task-completion rate, but users report more incorrect side effects and operating cost has doubled. What telemetry would you expect, and how would you investigate the problem?

## 10. Tool and credential boundary

An agent needs to read source code, query work items, install approved packages, and occasionally call an internal deployment system. Design the tool and credential boundary. What should the model see, and what should remain outside its execution environment?

## 11. Cost, latency, and reliability

A multi-agent workflow produces high-quality results, but takes twelve minutes and costs too much per task. How would you reduce cost and latency without losing the reliability that justified the workflow?

## 12. Autonomy and escalation

A coding agent can modify code, tests, build files, and CI configuration. How would you decide which actions can run autonomously, which require approval, and when the agent must stop and escalate because it is uncertain or the potential impact is too high?
