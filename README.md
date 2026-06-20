
# CVS Supplemental Benefits AI Assistant

A cloud-native portfolio project demonstrating practical AI adoption, Supplemental Benefits workflows, API design, observability, reliability, and reusable engineering patterns.

## Why this project is relevant

This project aligns with a Senior Manager, Software Development Engineering role focused on:

- Supplemental Benefits modernization
- AI adoption in engineering and product workflows
- Cloud-native APIs
- Distributed systems and event-driven thinking
- Observability, reliability, and operational excellence
- Secure, maintainable software development
- Reusable engineering patterns

## What the app does

The app simulates a benefits platform where a member can:

- View available supplemental benefits
- Check sample eligibility
- Ask an AI-style assistant about benefits
- Receive safe next-step guidance

The AI assistant is implemented as a mock service so the app can run without a paid AI API key. The design intentionally separates the AI service behind an interface so OpenAI, Azure OpenAI, Google Vertex AI, AWS Bedrock, or another provider could be added later.

## Tech Stack

- C# / .NET 8 Minimal API
- REST APIs
- Mock AI assistant service
- xUnit tests
- Docker
- GitHub Actions CI

## Run locally

```bash
cd src/CvsBenefitsAiAssistant.Api
dotnet run
```

Try:

```text
GET  /health
GET  /api/benefits
GET  /api/members/M1001/benefits
POST /api/assistant/ask
```

Example:

```bash
curl -X POST http://localhost:5000/api/assistant/ask \
  -H "Content-Type: application/json" \
  -d "{\"memberId\":\"M1001\",\"question\":\"What dental benefits am I eligible for?\"}"
```

## Interview talking points

- How to introduce Generative AI safely into a regulated benefits workflow
- How cloud APIs can support web, mobile, and contact-center channels
- How to separate business rules from AI orchestration
- How to evolve this into GCP using Cloud SQL, Pub/Sub, Cloud Run, and Cloud Monitoring
- How observability, testing, CI/CD, and health checks support operational excellence
