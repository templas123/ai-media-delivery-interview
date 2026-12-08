# AI-Assisted Development Challenge

**This practical challenge takes 90 minutes and follows a separate 30-minute discussion.** The practical section includes 60 minutes for investigation and implementation and 30 minutes for review. The full interview is 120 minutes. The discussion questions are in [INTERVIEWEE_QUESTIONS.md](INTERVIEWEE_QUESTIONS.md); they are open-ended prompts, not a test with one correct answer. The practical challenge starts after that discussion.

Use any AI-development tools you normally use: Claude Code, Devin, Cursor, GitHub Copilot, Codex, subagents, scripts, custom instructions, MCP/tools, or other coding agents. We care about how you work with them as much as the result. You own everything your agents produce.

## 1. Situation

This service delivers media files to clients. It began as a prototype and works for small files over reliable connections. The situation has changed:

- media files may be several GB;
- clients may have slow connections or disconnect mid-download;
- edge nodes may fail, or may not contain the requested content;
- many clients request media concurrently;
- memory usage has become excessive;
- failure behavior is difficult to understand.

No CDN or streaming background is needed.

## 2. Current architecture

```mermaid
flowchart LR
    Client -->|GET /media/id| API[Media API]
    API -->|1. select edge, ask for media| Edge[Edge Node]
    Edge -->|media content| API
    API -.->|2. fallback if edge returns no content| Origin[(Origin Storage<br/>local filesystem)]
    Origin -.->|media content| API
    API -->|3. media| Client
```

A client calls `GET /media/{id}`. The service selects an edge, asks it for the media, falls back to origin if the edge does not return content, and returns the media to the client.

This is the intended design. The service has evolved over time, and some runtime behavior may not live where you initially expect. Understand the actual execution path before making substantial changes.

## 3. Problem

Make this service behave acceptably under the conditions in section 1. Symptoms only are given here; finding the causes is part of the exercise. Investigate the actual system, identify the most important problems, prioritize them, and improve the part you judge most valuable.

## 4. Existing code

See `README.md` for how to build, test and run. All starter tests pass. Whether they are sufficient is for you to judge.

## 5. Assemble your AI development approach

Show how you organize AI for this task. You may create `AGENTS.md`, repository instructions, specialized agents (investigation, architecture, implementation, testing, review), scripts, validation harnesses, Docker, JS tooling, architecture docs, ADRs, CI-like checks or other tooling. You may equally decide these are unnecessary. We evaluate engineering judgment, not the number of tools created.

Expected flow:

- **A. Understanding:** what the system does, the request flow, the important components, the important problems you discover.
- **B. AI development setup:** how you organized your AI tools.
- **C. Plan before substantial implementation:** problem understanding, implementation plan, AI strategy, validation strategy, explicit non-goals.

## 6. Improve and validate the service

- **D. Implementation:** improve the service.
- **E. Validation:** provide deterministic evidence appropriate to your change. Possibilities (none required): tests, failure simulation, build validation, static analysis, scripts or smoke tests.

## 7. Scope

You do not need to build authentication, authorization, billing, DRM, video encoding, adaptive bitrate streaming, a frontend, a real CDN, real cloud infrastructure or a production database. You may discuss them, but do not spend implementation time on them.

You will not have time to fix everything. Choosing what to do, and what not to do, is part of the assessment.

## 8. Final review

Implementation stops 60 minutes after the practical challenge begins. Use the final 30 minutes to present:

- **F. Review before finishing:** inspect the git diff and run your validation. Explain what your tests prove and what they do not prove; the inherited and resulting architecture; what the AI produced and what you personally verified; what you do not trust; your merge/release decision; next steps.
- **G. Team AI workflow:** what would you leave in this repository so another developer could use the same AI-development process?
