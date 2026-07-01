# Security Policy

## Supported version

This educational MVP supports the latest revision of the `main` branch. It is
not a production-hosted service and does not receive long-term release support.

## Reporting a vulnerability

Do not disclose a suspected vulnerability in a public issue. Use GitHub's
private vulnerability reporting feature when it is enabled for the repository,
or contact the repository owner privately.

Include the affected component, reproduction steps, impact, and any proposed
mitigation. Avoid including real credentials or personal data in the report.

## Development credentials

Values committed in `.env.example`, application settings, documentation, and
Docker Compose are local demonstration defaults. They are intentionally public
and must be replaced through environment variables before any non-local use.

See `docs/security-quality.md` for the dependency audit and secret-handling
guidance used by this project.

