# Media Delivery Service

A small ASP.NET Core Minimal API that serves media files. `GET /media/{id}` selects an edge node, asks it for the media, and falls back to origin storage when the edge cannot provide it.

## Interview format

The interview is 120 minutes total: a 30-minute discussion of the open-ended questions in [INTERVIEWEE_QUESTIONS.md](INTERVIEWEE_QUESTIONS.md), followed by a 90-minute practical section with 60 minutes for investigation and implementation and 30 minutes for review. The discussion is not a coding task and has no single correct answers.

Before the interview, read the [candidate brief](CANDIDATE_BRIEF.md). When the practical exercise begins, start with [CHALLENGE.md](CHALLENGE.md).

## Requirements

- .NET 10 SDK. Run `dotnet --list-sdks` and check for a `10.0` entry.

No Docker, database, or cloud account is needed. The repository builds and runs from a clean checkout. Rebuilding the native runtime additionally requires CMake and a compatible C++17 compiler; they are not needed to build or run the service with the checked-in artifacts.

Prebuilt native runtime artifacts are provided for Windows x64 and Linux x64. Other operating systems and architectures are not currently supported.

## Commands

Run from this directory:

```sh
dotnet restore
dotnet build
dotnet test
dotnet run --project src/MediaDelivery.Api
```

The API listens on the URL printed at startup (typically `http://localhost:5000`).

## Try it

Small fixtures are committed under `sample-data/` (see `sample-data/README.md`):

```sh
curl http://localhost:5000/health
curl http://localhost:5000/media/demo
curl http://localhost:5000/media/edge-demo
curl -i http://localhost:5000/media/missing
```

## Optional manual experiments

Larger local files can be generated (they are ignored by Git):

```sh
./scripts/create-test-media.sh large-sample 512        # Linux
./scripts/create-test-media.ps1 -Name large-sample -SizeMb 512   # Windows
```

A slow client can be simulated with:

```sh
curl --limit-rate 128k http://localhost:5000/media/large-sample -o /dev/null
```

Use whatever measurement tools you prefer.

## Configuration

- `SampleDataPath` (optional): folder containing `origin/` and `edges/`. By default the nearest `sample-data` folder from the working directory upwards is used.
