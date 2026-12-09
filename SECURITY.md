# Security Policy

This document describes the security-maintenance scope of **AT.Extensions.Library**, the framework compatibility represented by the current source tree, and the procedure for reporting a potential vulnerability.

**Last reviewed:** 2026-12-09

## 1. Security scope

This policy applies to:

- Source code maintained in this repository.
- Project, build, and packaging configuration maintained in this repository.
- Official packages and release artifacts produced from this repository, once published.
- Security-relevant behavior introduced by the way this repository integrates its direct dependencies.

Third-party runtimes and packages remain maintained by their respective upstream projects. A vulnerability in an upstream dependency should be reported to that project as well. Please also notify this repository when the vulnerable dependency is used by an AT.Extensions component and creates a security impact in that component.

## 2. Supported releases

The repository's GitHub Releases page currently contains no published releases. The `AT.Extensions.XML` project file declares package version `1.0.0`, but project-file metadata alone should not be interpreted as confirmation that a corresponding official release artifact has been published.

Until official stable releases are published, security reports will be considered against the current repository development line on a best-effort basis. No fixed response-time or security-fix SLA is currently offered.

When stable component releases are published, the intended release-support policy is:

| Release line | Security-fix policy |
|---|---|
| Latest stable release of a component | Eligible for security fixes |
| Earlier stable releases | Not supported by default unless explicitly listed in a release notice or this policy |
| Preview and other pre-release builds | Intended for evaluation; no production security-support commitment |
| Unreleased or locally modified builds | Best-effort review only; no release-support commitment |

A release's support status is separate from the .NET target frameworks compiled by the project. A package targeting an older framework does not make that framework supported by Microsoft.

## 3. .NET framework compatibility and upstream lifecycle

The current `AT.Extensions.XML.csproj` declares `net7.0`, `net8.0`, `net9.0`, `net10.0`, and `net11.0` as target frameworks. The following table distinguishes that project configuration from Microsoft's runtime support lifecycle. Status and dates below were checked on **December 9, 2026**.

| Target framework | Declared by this project | Microsoft lifecycle status on 2026-12-09 | End of Microsoft support |
|---|---:|---|---|
| `.NET 11` | Yes | Supported (STS) | November 14, 2028 |
| `.NET 10` | Yes | Supported (LTS) | November 14, 2028 |
| `.NET 9` | Yes | End of support | November 10, 2026 |
| `.NET 8` | Yes | End of support | November 10, 2026 |
| `.NET 7` | Yes | End of support | May 14, 2024 |

**Important:** Multi-targeting or successfully compiling for `.NET 7`, `.NET 8`, or `.NET 9` does not mean those runtimes continue to receive Microsoft security updates. For security-sensitive deployments, use a currently supported .NET runtime, keep it patched, and consult Microsoft's [official .NET Support Policy](https://dotnet.microsoft.com/en-us/platform/support/policy) for the latest lifecycle information.

The test project currently targets `net10.0`.

## 4. How to report a vulnerability

Use GitHub's private vulnerability-reporting channel:

**[Report a vulnerability privately](https://github.com/Amirreza-Tabeshfard/AT.Extensions.Library/security/advisories/new)**

Please do not disclose suspected vulnerabilities through public GitHub issues, discussions, pull requests, or other public channels before coordinating with the maintainer.

Include as much of the following information as you can safely provide:

1. **Affected component:** project/package name, version or commit, target framework, and relevant dependency versions.
2. **Impact:** what an attacker could achieve, the affected security boundary, and any required privileges or user interaction.
3. **Reproduction:** concise steps, a minimal proof of concept, and expected versus actual behavior.
4. **Environment:** runtime, operating system, hosting model, and relevant configuration, where applicable.
5. **Mitigation:** any workaround or suggested remediation you have identified.

Do not include passwords, access tokens, private keys, production data, or other sensitive information in a report. Use a sanitized reproduction instead.

If GitHub's private reporting channel is unavailable, contact the repository maintainer privately through GitHub rather than publishing technical details.

## 5. Triage and coordinated disclosure

After receiving a report, the maintainer will make a reasonable effort to:

1. Acknowledge and review the report.
2. Reproduce the issue or request additional information when necessary.
3. Determine affected components, versions, target frameworks, and the likely severity.
4. Decide whether the issue is in repository code, project configuration, or an upstream dependency.
5. Coordinate a fix or mitigation and prepare an appropriate release when the issue is confirmed.
6. Publish a GitHub Security Advisory or other public notice when appropriate after users have a reasonable opportunity to update.

Response and remediation times depend on the report's severity, reproducibility, complexity, and maintainer availability. **No guaranteed response or remediation deadline is offered.**

### If the report is accepted

The reporter will be informed when reasonably possible. The maintainer will work on a fix or mitigation and determine whether a security advisory is appropriate. Reporter credit may be included in the advisory unless the reporter requests otherwise.

### If the report is declined

The maintainer will provide an explanation when reasonably possible. A report may be declined when the behavior is expected, cannot be reproduced, is outside this repository's control, or does not present a security impact. Additional evidence may be requested before a final decision.

## 6. Responsible disclosure

Please allow the maintainer a reasonable opportunity to investigate and coordinate remediation before public disclosure. Do not access, modify, or retain data that does not belong to you while investigating a suspected issue. Keep proof-of-concept activity limited to systems and data you are authorized to test.

## 7. Security expectations for consumers

Consumers should:

- Use official, verifiable release artifacts when available and review release notes before upgrading.
- Keep the .NET runtime and all direct and transitive dependencies updated.
- Review dependency licenses and security advisories applicable to their own deployment.
- Avoid deploying on .NET versions that have reached end of support when a supported runtime is available.
- Review the source and dependency changes relevant to their own threat model; this project does not claim that every release has undergone an independent security audit or penetration test.

This policy may be updated as the repository's release process, maintainership, and component set evolve.
